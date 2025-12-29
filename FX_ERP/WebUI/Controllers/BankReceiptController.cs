using Microsoft.AspNetCore.Mvc;
using SimpleBankReceiptApp.Domain;
using SimpleBankReceiptApp.Domain.Models;
using SimpleBankReceiptApp.Domain.Accounts;
using System.Text;
using System.Text.Json;
using WebUI.Models;

namespace WebUI.Controllers
{
    public class BankReceiptController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ILogger<BankReceiptController> _logger;
        private readonly string _apiBaseUrl = "http://localhost:5271/api"; // Update with your API URL

        public BankReceiptController(IHttpClientFactory httpClientFactory, IWebHostEnvironment webHostEnvironment, ILogger<BankReceiptController> logger)
        {
            _httpClientFactory = httpClientFactory;
            _webHostEnvironment = webHostEnvironment;
              _logger = logger;
        }

        // GET: BankReceipt/Index
        public async Task<IActionResult> Index(GridParams gridParams)
        {
            // Set defaults
            if (gridParams.PageNumber < 1) gridParams.PageNumber = 1;
            if (gridParams.PageSize < 1) gridParams.PageSize = 10;
            if (string.IsNullOrEmpty(gridParams.SortColumn)) gridParams.SortColumn = "THT_DATE";
            if (string.IsNullOrEmpty(gridParams.SortDirection)) gridParams.SortDirection = "desc";

            var client = _httpClientFactory.CreateClient("BankApiClient");
            
            var url = $"{_apiBaseUrl}/BankReceipts/paged" +
                      $"?pageNumber={gridParams.PageNumber}" +
                      $"&pageSize={gridParams.PageSize}" +
                      $"&sortColumn={gridParams.SortColumn}" +
                      $"&sortDirection={gridParams.SortDirection}" +
                      $"&searchTerm={gridParams.SearchTerm}";

            var response = await client.GetAsync(url);
            
            ViewBag.SortColumn = gridParams.SortColumn;
            ViewBag.SortDirection = gridParams.SortDirection;
            ViewBag.SearchTerm = gridParams.SearchTerm;

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<PagedResult<BankReceiptHead>>(content, new JsonSerializerOptions 
                { 
                    PropertyNameCaseInsensitive = true 
                });
                return View(result);
            }

            return View(new PagedResult<BankReceiptHead>
            {
                Data = new List<BankReceiptHead>(),
                TotalCount = 0,
                PageNumber = gridParams.PageNumber,
                PageSize = gridParams.PageSize
            });
        }

        // GET: BankReceipt/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            HttpContext.Session.SetString("Username", "Ambika");
            var model = new BankReceiptViewModel();
            var client = _httpClientFactory.CreateClient();

            // Fetch Profit Centres
            var profitCentresResponse = await client.GetAsync($"{_apiBaseUrl}/ProfitCentres?compCode=161");
            if (profitCentresResponse.IsSuccessStatusCode)
            {
                var content = await profitCentresResponse.Content.ReadAsStringAsync();
                model.ProfitCentres = JsonSerializer.Deserialize<List<ProfitCentre>>(content, 
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }

            // Fetch Accounts
            var accountsResponse = await client.GetAsync($"{_apiBaseUrl}/Accounts");
            if (accountsResponse.IsSuccessStatusCode)
            {
                var content = await accountsResponse.Content.ReadAsStringAsync();
                model.Accounts = JsonSerializer.Deserialize<List<Account>>(content, 
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }

            // Fetch Analysis Codes
            var analysisCodesResponse = await client.GetAsync($"{_apiBaseUrl}/AnalysisCodes?compCode=161");
            if (analysisCodesResponse.IsSuccessStatusCode)
            {
                var content = await analysisCodesResponse.Content.ReadAsStringAsync();
                model.AnalysisCodes = JsonSerializer.Deserialize<List<AnalysisCode>>(content, 
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }

            // Add one empty detail row
            model.Details.Add(new BankReceiptDetail());

            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BankReceiptViewModel model)
        {
            _logger.LogDebug("Create called in MVC controller with model: {@Model}", model);

            // Ensure model objects exist (avoid null reference)
            model ??= new BankReceiptViewModel();
            model.Head ??= new BankReceiptHead();
            model.Details ??= new List<BankReceiptDetail>();

            // Basic server-side validations
            // Ensure at least one detail row exists and has a positive amount
            if (model.Details.All(d => (d.CrAmount.GetValueOrDefault()) == 0))
            {
                ModelState.AddModelError("", "At least one detail row with a credit amount is required.");
            }

            var lastIndex = model.Details.Count - 1;
            try {
                model.Details.RemoveAt(lastIndex);
            }
            catch (Exception ex)
            {

            }
           
            ModelState
                .Where(m => m.Key.Contains($"Details[{lastIndex}]"))
                .ToList()
                .ForEach(k => ModelState.Remove(k.Key));

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Model state invalid when creating: {@ModelState}", ModelState);
                // Reload dropdowns & return view so user can correct
               // await PopulateCreateDropdowns(model);
                return View(model);
            }

            try
            {
                // File upload (if any)
                if (model.DocFile != null)
                {
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(model.DocFile.FileName);
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.DocFile.CopyToAsync(fileStream);
                    }

                    model.Head.DocPath = "/uploads/" + uniqueFileName;
                }

                // Prepare request payload (only include necessary fields)
                //var requestData = new
                //{
                //    Head = model.Head,
                //    Details = model.Details.Select(d => new
                //    {
                //        d.ChCode,
                //        d.Narration,
                //        CrAmount = d.CrAmount.GetValueOrDefault(0),
                //        AmId = d.AmId
                //    }).ToList()
                //};

                var thtDate = model.Head.Date >= new DateTime(1753, 1, 1) ? model.Head.Date : DateTime.Now;
                var chqDate = model.Head.ChqDate.HasValue && model.Head.ChqDate.Value > DateTime.MinValue
              ? model.Head.ChqDate.Value
              : (DateTime?)null;

                var requestData = new
                {
                    Head = new
                    {
                        THT_VCHNO_DISPLAY = model.Head.VchNo,
                        THT_DATE = thtDate,  // model.Head.Date > DateTime.MinValue ? model.Head.Date : (DateTime?)null,
                        THT_AC_CODE = model.Head.AcCode,
                        THT_CHQ_NO = model.Head.ChqNo,
                        THT_CHQ_DATE = chqDate,  
                        THT_DR_AMOUNT = model.Head.DrAmount,
                        THT_CR_AMOUNT = model.Head.CrAmount,
                        THT_NARRATION = model.Head.Narration,
                        THT_DRAWEE_BANK = model.Head.DraweeBank,
                        THT_VH_ID = model.Head.PfId,
                        IS_DELETED = model.Head.IsDeleted,
                        COMP_CODE = model.Head.CompCode
                    },
                    Details = model.Details.Select(d => new
                    {
                        //TDT_THT_ID = 0,              // API will assign the Head ID after insert
                        TDT_CH_CODE = d.ChCode,
                        TDT_AM_ID = d.AmId,          // If you have AM_ID
                        TDT_NARRATION = d.Narration,
                        TDT_DR_AMOUNT = d.DrAmount,
                        TDT_CR_AMOUNT = d.CrAmount
                        //TDT_INV_NUMB = d.InvNumb     // If you have invoice number
                    }).ToList()
                };

                var client = _httpClientFactory.CreateClient();
                var json = JsonSerializer.Serialize(requestData, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var apiUrl = $"{_apiBaseUrl}/BankReceipts";

                _logger.LogDebug("Posting to API URL: {Url} Payload: {Payload}", apiUrl, json);
                var response = await client.PostAsync(apiUrl, content);
                var respText = await response.Content.ReadAsStringAsync();

                _logger.LogDebug("API response status: {Status} body: {Body}", response.StatusCode, respText);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Success"] = "Receipt saved successfully.";
                    return RedirectToAction(nameof(Create));
                }
                else
                {
                    // Try to extract error message if present
                    _logger.LogError("API create failed: {Status} {Body}", response.StatusCode, respText);
                    ModelState.AddModelError("", "Failed to save receipt to API. " + (respText ?? "See logs."));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception in Create POST");
                ModelState.AddModelError("", "An error occurred while saving. " + ex.Message);
            }

            // If we reach here reload dropdowns and show view with errors
            //await PopulateCreateDropdowns(model);
            return View(model);
        }
        // POST: BankReceipt/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Createold(BankReceiptViewModel model)
        {
            _logger.LogDebug("Create called in MVC controller with model: {@Model}", model);

            if (ModelState.IsValid)
            {
                var client = _httpClientFactory.CreateClient();

                // Handle File Upload
                if (model.DocFile != null)
                {
                    string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
                    if (!Directory.Exists(uploadsFolder)) 
                        Directory.CreateDirectory(uploadsFolder);

                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + model.DocFile.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.DocFile.CopyToAsync(fileStream);
                    }

                    model.Head.DocPath = "/uploads/" + uniqueFileName;
                }

                // Send to API
                var requestData = new
                {
                    Head = model.Head,
                    Details = model.Details
                };

                var json = JsonSerializer.Serialize(requestData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var apiUrl = $"{_apiBaseUrl}/BankReceipts";
                _logger.LogDebug("Posting to API URL: {Url}", apiUrl);
                var response = await client.PostAsync(apiUrl, content);
                _logger.LogDebug("API response status: {Status}", response.StatusCode);
                var respText = await response.Content.ReadAsStringAsync();
                _logger.LogDebug("API response body: {Body}", respText);
                if (response.IsSuccessStatusCode)
                {
                    return RedirectToAction(nameof(Index));
                }
                else
                    return View(model);
            }

            // Reload dropdowns if validation fails
            return await Create();
        }

        // GET: BankReceipt/SearchHeads
        [HttpGet]
        public async Task<IActionResult> SearchHeads(string term, int? pageNumber,int? pageSize)
        {
            int pn = pageNumber ?? 1;
            int ps = pageSize ?? 10;
            var url = $"{_apiBaseUrl}/BankReceipts/search?term={Uri.EscapeDataString(term ?? string.Empty)}" +
          $"&pageNumber={pn}&pageSize={ps}";

            var client = _httpClientFactory.CreateClient();
           // var url = $"{_apiBaseUrl}/BankReceipts/search?term={Uri.EscapeDataString(term ?? string.Empty)}&pageNumber=1&pageSize=10";
            var response = await client.GetAsync(url);
            // var response = await client.GetAsync($"{_apiBaseUrl}/BankReceipts/search?term={Uri.EscapeDataString(term ?? string.Empty)}");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                // var heads = JsonSerializer.Deserialize<List<BankReceiptHead>>(content, 
                // new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                var heads = JsonSerializer.Deserialize<PagedResult<BankReceiptHead>>(content, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                return Json(heads);
            }
            else
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                //return StatusCode((int)response.StatusCode, new { error = errorContent });
            }
            return Json(new List<BankReceiptHead>());
        }

        // GET: BankReceipt/GetGridAccounts
        [HttpGet]
        public async Task<IActionResult> GetGridAccounts()
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"{_apiBaseUrl}/Accounts/grid?compCode=161");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var accounts = JsonSerializer.Deserialize<List<Account>>(content, 
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                return Json(accounts);
            }

            return Json(new List<Account>());
        }

        // GET: BankReceipt/GetReceipt
        [HttpGet]
        public async Task<IActionResult> GetReceipt(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"{_apiBaseUrl}/BankReceipts/{id}");

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                return Content(content, "application/json");
            }

            return NotFound();
        }
     
       
            // POST: BankReceipt/Update
            [HttpPost]
        public async Task<IActionResult> Update(BankReceiptViewModel model)
        {
            if (model.Head.Id == 0) 
                return BadRequest("Invalid ID");

            var client = _httpClientFactory.CreateClient();

            // Handle File Upload
            if (model.DocFile != null)
            {
                string uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
                if (!Directory.Exists(uploadsFolder)) 
                    Directory.CreateDirectory(uploadsFolder);

                string uniqueFileName = Guid.NewGuid().ToString() + "_" + model.DocFile.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await model.DocFile.CopyToAsync(fileStream);
                }

                model.Head.DocPath = "/uploads/" + uniqueFileName;
            }

            // Send to API
            var requestData = new
            {
                Head = model.Head,
                Details = model.Details
            };

            var json = JsonSerializer.Serialize(requestData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PutAsync($"{_apiBaseUrl}/BankReceipts/{model.Head.Id}", content);

            if (response.IsSuccessStatusCode)
            {
                return Json(new { success = true });
            }

            return Json(new { success = false });
        }

        // POST: BankReceipt/Confirm
        [HttpPost]
        public async Task<IActionResult> Confirm(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.PostAsync($"{_apiBaseUrl}/BankReceipts/{id}/confirm", null);

            if (response.IsSuccessStatusCode)
            {
                return Json(new { success = true });
            }

            return Json(new { success = false });
        }
    }
}
