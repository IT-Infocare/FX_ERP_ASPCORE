# Account Search Modal - Reusable Component

## Overview
The Account Search Modal is a reusable component that provides account search and selection functionality across multiple pages in the application.

## Files
- **Partial View**: `Views/Shared/_AccountSearchModal.cshtml`
- **JavaScript Module**: `wwwroot/js/account-search-modal.js`

## Usage

### 1. Include the Partial View
In your Razor view (e.g., Create.cshtml), include the modal:

```cshtml
@* Include Reusable Account Search Modal *@
@await Html.PartialAsync("_AccountSearchModal")
```

### 2. Add Script Reference
In your `@section Scripts` block, add the JavaScript module:

```cshtml
@section Scripts {
    <script src="~/js/account-search-modal.js" asp-append-version="true"></script>
    <script>
        // Your page-specific scripts here
    </script>
}
```

### 3. Initialize the Module
Initialize the Account Search Modal with your account data:

```javascript
$(document).ready(function () {
    // Your accounts data (from Model or API)
    var accountsData = @Html.Raw(Json.Serialize(Model.Accounts));
    
    // Initialize the modal
    AccountSearchModal.init(accountsData, {
        targetCodeInput: '#Head_AcCode',      // Input field for account code
        targetNameSelect: '#BankNameSelect',  // Dropdown for account name
        onSelect: function(account) {
            // Custom callback when account is selected
            console.log('Account selected:', account);
        }
    });
});
```

### 4. Open the Modal
Attach the modal to a button click event:

```javascript
$("#btnSearchAccount").click(function() {
    AccountSearchModal.open('#Head_AcCode', '#BankNameSelect');
});
```

## HTML Structure

### Search Button
```html
<div class="input-group input-group-sm">
    <input asp-for="Head.AcCode" class="form-control" placeholder="Select Bank" />
    <button class="btn btn-outline-secondary" type="button" id="btnSearchAccount">
        <i class="fas fa-search"></i>
    </button>
</div>
```

### Dropdown (Optional - for synchronization)
```html
<select class="form-select form-select-sm" id="BankNameSelect">
    <option value="">Select Bank</option>
    @if (Model.Accounts != null)
    {
        foreach (var ac in Model.Accounts)
        {
            <option value="@ac.ChId">@ac.NameEng</option>
        }
    }
</select>
```

## Features

### 1. Search Functionality
- Real-time filtering as you type
- Searches across Code, English Name, and Arabic Name
- Case-insensitive search

### 2. Data Synchronization
The module automatically synchronizes:
- Selected account code → Input field
- Selected account ChId → Dropdown
- Dropdown selection → Input field
- Manual code entry → Dropdown selection

### 3. Bidirectional Sync
Add these event handlers for complete synchronization:

```javascript
// Sync Dropdown to Input
$("#BankNameSelect").change(function() {
    var chId = $(this).val();
    var account = accountsData.find(function(a) { return a.chId == chId; });
    if (account) {
        $("#Head_AcCode").val(account.code);
    }
});

// Sync Input to Dropdown
$("#Head_AcCode").change(function() {
    var code = $(this).val();
    var account = accountsData.find(function(a) { return a.code == code; });
    if (account) {
        $("#BankNameSelect").val(account.chId);
    }
});
```

## Configuration Options

```javascript
{
    modalId: '#accountSearchModal',          // Modal element ID
    searchInputId: '#accountSearchTerm',     // Search input ID
    tableId: '#accountSearchResultTable',    // Results table ID
    noResultsId: '#accountSearchNoResults',  // No results message ID
    targetCodeInput: null,                   // Target input for account code
    targetNameSelect: null,                  // Target dropdown for account name
    onSelect: null                           // Custom callback function
}
```

## API Methods

### init(data, options)
Initialize the modal with account data and configuration options.

```javascript
AccountSearchModal.init(accountsData, options);
```

### open(codeInputSelector, nameSelectSelector)
Open the modal and set target input fields.

```javascript
AccountSearchModal.open('#Head_AcCode', '#BankNameSelect');
```

### updateData(data)
Update the accounts data without reinitializing.

```javascript
AccountSearchModal.updateData(newAccountsData);
```

### selectAccount(code, chId, name)
Programmatically select an account.

```javascript
AccountSearchModal.selectAccount('ACC001', '123', 'Bank Account');
```

## Example: Complete Implementation

```cshtml
@* In your View *@
<div class="col-md-4">
    <div class="form-group">
        <label asp-for="Head.AcCode" class="form-label">Bank Account</label>
        <div class="input-group input-group-sm">
            <input asp-for="Head.AcCode" class="form-control" placeholder="Select Bank" />
            <button class="btn btn-outline-secondary" type="button" id="btnSearchAccount">
                <i class="fas fa-search"></i>
            </button>
        </div>
    </div>
</div>

<div class="col-md-4">
    <div class="form-group">
        <label class="form-label">Bank Name</label>
        <select class="form-select form-select-sm" id="BankNameSelect">
            <option value="">Select Bank</option>
            @foreach (var ac in Model.Accounts)
            {
                <option value="@ac.ChId">@ac.NameEng</option>
            }
        </select>
    </div>
</div>

@* Include Modal *@
@await Html.PartialAsync("_AccountSearchModal")

@section Scripts {
    <script src="~/js/account-search-modal.js"></script>
    <script>
        $(document).ready(function () {
            var accountsData = @Html.Raw(Json.Serialize(Model.Accounts));
            
            AccountSearchModal.init(accountsData, {
                targetCodeInput: '#Head_AcCode',
                targetNameSelect: '#BankNameSelect'
            });

            $("#btnSearchAccount").click(function() {
                AccountSearchModal.open('#Head_AcCode', '#BankNameSelect');
            });

            // Bidirectional sync
            $("#BankNameSelect").change(function() {
                var chId = $(this).val();
                var account = accountsData.find(a => a.chId == chId);
                if (account) $("#Head_AcCode").val(account.code);
            });

            $("#Head_AcCode").change(function() {
                var code = $(this).val();
                var account = accountsData.find(a => a.code == code);
                if (account) $("#BankNameSelect").val(account.chId);
            });
        });
    </script>
}
```

## Account Data Structure

The module expects account objects with the following structure:

```javascript
{
    id: 1,              // Account ID
    chId: "123",        // Chart ID (used for dropdown value)
    code: "ACC001",     // Account Code
    nameEng: "Bank Account",  // English Name
    nameAr: "حساب بنكي"       // Arabic Name (optional)
}
```

## Troubleshooting

### Modal not showing data
- Ensure `accountsData` is properly serialized: `@Html.Raw(Json.Serialize(Model.Accounts))`
- Check browser console for JavaScript errors
- Verify the modal is initialized after DOM is ready

### Dropdown not syncing
- Ensure the dropdown uses `chId` as the value attribute
- Verify account data has both `code` and `chId` properties
- Check that sync event handlers are properly attached

### Search not working
- Verify account objects have `code`, `nameEng`, or `nameAr` properties
- Check that the search input ID matches configuration
- Ensure the modal is properly initialized with data

## Browser Compatibility
- Modern browsers (Chrome, Firefox, Edge, Safari)
- Requires jQuery and Bootstrap 5
- Uses ES5-compatible JavaScript for broader support
