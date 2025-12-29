# Account Code and Dropdown Synchronization

## How It Works

### Flow Diagram

```
┌─────────────────────────────────────────────────────────────────┐
│                    ACCOUNT SELECTION FLOW                        │
└─────────────────────────────────────────────────────────────────┘

┌──────────────────┐
│  User clicks     │
│  Search Button   │
└────────┬─────────┘
         │
         ▼
┌──────────────────┐
│  Modal Opens     │
│  Shows Accounts  │
└────────┬─────────┘
         │
         ▼
┌──────────────────┐
│  User Selects    │
│  Account from    │
│  Modal           │
└────────┬─────────┘
         │
         ▼
┌─────────────────────────────────────────────────────────────────┐
│              AccountSearchModal.selectAccount()                  │
│                                                                  │
│  1. Sets Input Field (#Head_AcCode) = account.code              │
│     Example: "ACC001"                                            │
│                                                                  │
│  2. Sets Dropdown (#BankNameSelect) = account.chId              │
│     Example: "123" (which displays "Bank of America")           │
│                                                                  │
│  3. Triggers 'change' events on both elements                   │
└─────────────────────────────────────────────────────────────────┘
         │
         ▼
┌─────────────────────────────────────────────────────────────────┐
│                    RESULT                                        │
│                                                                  │
│  Input Field:  [ACC001]                                         │
│  Dropdown:     [Bank of America ▼]  ← Shows account name!      │
└─────────────────────────────────────────────────────────────────┘
```

## Bidirectional Synchronization

### Scenario 1: User Selects from Modal
```
Modal Selection (Account: ACC001, ChId: 123, Name: "Bank of America")
    ↓
Input Field = "ACC001"
    ↓
Dropdown = 123 (displays "Bank of America")
```

### Scenario 2: User Changes Dropdown Manually
```
User selects "Chase Bank" from dropdown (ChId: 456)
    ↓
Dropdown change event fires
    ↓
Find account with chId = 456
    ↓
Input Field = account.code (e.g., "ACC002")
```

### Scenario 3: User Types Code Manually
```
User types "ACC003" in input field
    ↓
Input change event fires
    ↓
Find account with code = "ACC003"
    ↓
Dropdown = account.chId (e.g., 789, displays "Wells Fargo")
```

## Data Structure

### Account Object
```javascript
{
    id: 1,                    // Database ID
    chId: "123",              // Chart ID (used as dropdown value)
    code: "ACC001",           // Account Code (displayed in input)
    nameEng: "Bank of America", // English Name (displayed in dropdown)
    nameAr: "بنك أوف أمريكا"    // Arabic Name (optional)
}
```

### HTML Elements

#### Input Field (Account Code)
```html
<input asp-for="Head.AcCode" 
       id="Head_AcCode" 
       class="form-control" 
       placeholder="Select Bank" />
```
- Displays: Account **Code** (e.g., "ACC001")
- Value: Account **Code**

#### Dropdown (Bank Name)
```html
<select id="BankNameSelect" class="form-select form-select-sm">
    <option value="">Select Bank</option>
    <option value="123">Bank of America</option>  ← ChId as value
    <option value="456">Chase Bank</option>
    <option value="789">Wells Fargo</option>
</select>
```
- Displays: Account **Name** (e.g., "Bank of America")
- Value: Account **ChId** (e.g., "123")

## Console Output Examples

### When Account is Selected from Modal:
```
📋 Account selected: {code: "ACC001", chId: "123", name: "Bank of America"}
✅ Code input updated: ACC001
✅ Dropdown updated successfully: {chId: "123", name: "Bank of America"}
🔄 Dropdown changed. ChId: 123
✅ Synced code to input: ACC001 ( Bank of America )
```

### When Dropdown is Changed:
```
🔄 Dropdown changed. ChId: 456
✅ Synced code to input: ACC002 ( Chase Bank )
```

### When Code is Typed Manually:
```
🔄 Code input changed. Code: ACC003
✅ Synced dropdown to: Wells Fargo (ChId: 789)
```

### When Invalid Value is Entered:
```
🔄 Code input changed. Code: INVALID
⚠️ Account not found for code: INVALID
```

## Key Points

1. **ChId is the Key**: The dropdown uses `chId` as its value, not `code` or `id`
2. **Automatic Sync**: When you select from modal, both fields update automatically
3. **Bidirectional**: Changes in either field update the other
4. **Visual Feedback**: Console logs show exactly what's happening
5. **Error Handling**: Warns if account is not found

## Troubleshooting

### Dropdown Shows Blank After Selection
**Problem**: Dropdown value is set but shows empty
**Solution**: Ensure dropdown options use `chId` as value:
```html
<option value="@ac.ChId">@ac.NameEng</option>
```

### Dropdown Not Updating
**Problem**: Dropdown doesn't change when account is selected
**Solution**: Check console for warnings. Verify:
1. Account has `chId` property
2. Dropdown has option with matching `chId` value
3. AccountSearchModal is initialized with correct selector

### Code Not Syncing to Dropdown
**Problem**: Typing code doesn't select dropdown
**Solution**: Verify:
1. Account has both `code` and `chId` properties
2. Change event handler is attached
3. Account exists in `accountsData` array
