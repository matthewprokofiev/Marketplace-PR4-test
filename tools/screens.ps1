param([string]$Exe, [string]$Out = "screens")
$ErrorActionPreference = "Stop"

Add-Type -AssemblyName UIAutomationClient, UIAutomationTypes, System.Drawing
Add-Type -TypeDefinition @"
using System;
using System.Runtime.InteropServices;
public static class Win
{
    [StructLayout(LayoutKind.Sequential)]
    public struct RECT { public int Left, Top, Right, Bottom; }
    [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr hWnd, IntPtr after, int x, int y, int cx, int cy, uint flags);
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd);
    [DllImport("user32.dll")] public static extern bool SetCursorPos(int x, int y);
    [DllImport("user32.dll")] public static extern bool PostMessage(IntPtr hWnd, uint msg, IntPtr w, IntPtr l);
    [DllImport("dwmapi.dll")] public static extern int DwmGetWindowAttribute(IntPtr hWnd, int attr, out RECT rect, int size);
}
"@

$AE = [System.Windows.Automation.AutomationElement]
$Scope = [System.Windows.Automation.TreeScope]
$CT = [System.Windows.Automation.ControlType]
$Invoke = [System.Windows.Automation.InvokePattern]::Pattern
$Value = [System.Windows.Automation.ValuePattern]::Pattern
$SelItem = [System.Windows.Automation.SelectionItemPattern]::Pattern
$Expand = [System.Windows.Automation.ExpandCollapsePattern]::Pattern
$ToggleP = [System.Windows.Automation.TogglePattern]::Pattern

New-Item -ItemType Directory -Force $Out | Out-Null
$exePath = (Resolve-Path $Exe).Path
$script:proc = Start-Process $exePath -PassThru -WorkingDirectory (Split-Path $exePath)
$script:shot = 0
$script:failed = 0

function Cond($prop, $value) { [System.Windows.Automation.PropertyCondition]::new($prop, $value) }
function AndC($a, $b) { [System.Windows.Automation.AndCondition]::new([System.Windows.Automation.Condition[]]@($a, $b)) }

function Get-Main {
    $cond = AndC (Cond $AE::ProcessIdProperty $script:proc.Id) ([System.Windows.Automation.NotCondition]::new((Cond $AE::ClassNameProperty "#32770")))
    for ($i = 0; $i -lt 60; $i++) {
        $w = $AE::RootElement.FindFirst($Scope::Children, $cond)
        if ($w) { return $w }
        Start-Sleep -Milliseconds 500
    }
    throw "Главное окно не найдено"
}

function El([string]$id, [int]$timeout = 8) {
    $cond = Cond $AE::AutomationIdProperty $id
    for ($i = 0; $i -lt $timeout * 4; $i++) {
        $e = (Get-Main).FindFirst($Scope::Descendants, $cond)
        if ($e) { return $e }
        Start-Sleep -Milliseconds 250
    }
    throw "Элемент $id не найден"
}

function Click([string]$id, [int]$wait = 1500) {
    (El $id).GetCurrentPattern($Invoke).Invoke()
    Start-Sleep -Milliseconds $wait
}

function Type-Text([string]$id, [string]$text) {
    (El $id).GetCurrentPattern($Value).SetValue($text)
    Start-Sleep -Milliseconds 300
}

function Select-Id([string]$id, [int]$wait = 1000) {
    (El $id).GetCurrentPattern($SelItem).Select()
    Start-Sleep -Milliseconds $wait
}

function Toggle-Id([string]$id) {
    (El $id).GetCurrentPattern($ToggleP).Toggle()
    Start-Sleep -Milliseconds 300
}

function Select-Row([string]$id, [int]$index, [int]$wait = 800) {
    $list = El $id
    $cond = [System.Windows.Automation.OrCondition]::new([System.Windows.Automation.Condition[]]@(
        (Cond $AE::ControlTypeProperty $CT::ListItem), (Cond $AE::ControlTypeProperty $CT::DataItem)))
    $items = $list.FindAll($Scope::Descendants, $cond)
    if ($items.Count -le $index) { throw "В $id только $($items.Count) строк" }
    $items[$index].GetCurrentPattern($SelItem).Select()
    Start-Sleep -Milliseconds $wait
}

function Select-Combo([string]$id, [int]$index) {
    $combo = El $id
    $combo.GetCurrentPattern($Expand).Expand()
    Start-Sleep -Milliseconds 600
    $items = $combo.FindAll($Scope::Descendants, (Cond $AE::ControlTypeProperty $CT::ListItem))
    if ($items.Count -le $index) { throw "В $id только $($items.Count) пунктов" }
    $items[$index].GetCurrentPattern($SelItem).Select()
    Start-Sleep -Milliseconds 300
    $combo.GetCurrentPattern($Expand).Collapse()
    Start-Sleep -Milliseconds 600
}

function Capture([IntPtr]$hwnd, [string]$name) {
    [Win]::SetCursorPos(1020, 760) | Out-Null
    [Win]::SetForegroundWindow($hwnd) | Out-Null
    Start-Sleep -Milliseconds 400
    $r = New-Object Win+RECT
    [Win]::DwmGetWindowAttribute($hwnd, 9, [ref]$r, [System.Runtime.InteropServices.Marshal]::SizeOf($r)) | Out-Null
    $bmp = New-Object System.Drawing.Bitmap(($r.Right - $r.Left), ($r.Bottom - $r.Top))
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.CopyFromScreen($r.Left, $r.Top, 0, 0, $bmp.Size)
    $script:shot++
    $bmp.Save((Join-Path $Out ("{0:D2}_{1}.png" -f $script:shot, $name)), [System.Drawing.Imaging.ImageFormat]::Png)
    $g.Dispose()
    $bmp.Dispose()
}

function Shot([string]$name) {
    Capture ([IntPtr](Get-Main).Current.NativeWindowHandle) $name
}

function Get-Dialog([int]$timeout = 6) {
    $cond = AndC (Cond $AE::ProcessIdProperty $script:proc.Id) (Cond $AE::ClassNameProperty "#32770")
    for ($i = 0; $i -lt $timeout * 4; $i++) {
        $d = $AE::RootElement.FindFirst($Scope::Children, $cond)
        if (-not $d) { $d = (Get-Main).FindFirst($Scope::Children, $cond) }
        if ($d) { return $d }
        Start-Sleep -Milliseconds 250
    }
    return $null
}

function Close-Dialog([string]$name = "", [int]$button = 2) {
    $d = Get-Dialog
    if (-not $d) { throw "Окно сообщения не появилось" }
    $hwnd = [IntPtr]$d.Current.NativeWindowHandle
    $text = ($d.FindAll($Scope::Descendants, (Cond $AE::ControlTypeProperty $CT::Text)) | ForEach-Object { $_.Current.Name }) -join " "
    Write-Host "     сообщение: $text"
    if ($name) { Capture $hwnd $name }
    [Win]::PostMessage($hwnd, 0x0111, [IntPtr]$button, [IntPtr]::Zero) | Out-Null
    Start-Sleep -Milliseconds 800
}

function Step([string]$name, [scriptblock]$body) {
    try {
        & $body
        Write-Host "OK   $name"
    }
    catch {
        Write-Host "FAIL $name : $($_.Exception.Message)"
        $script:failed++
        try { if (Get-Dialog 1) { Close-Dialog "error" } } catch { }
    }
}

$hwndMain = [IntPtr](Get-Main).Current.NativeWindowHandle
[Win]::SetWindowPos($hwndMain, [IntPtr]::Zero, 0, 0, 1000, 650, 0x0040) | Out-Null
Start-Sleep -Seconds 4

# ---------- каталог, вход, регистрация, отзыв ----------
Step "Каталог (гость)" { Shot "catalog_guest" }
Step "Поиск" { Type-Text txtSearch "кабель"; Click btnFind; Shot "search" }
Step "Фильтр по категории и цене" {
    Type-Text txtSearch ""; Select-Combo cbCategory 3; Type-Text txtMaxPrice "100"; Click btnFind; Shot "filter"
}
Step "Карточка товара (гость)" {
    Click btnReset; Type-Text txtSearch "Кабель"; Click btnFind; Select-Row lvProducts 0; Click btnDetails 2500; Shot "product_guest"
}
Step "Вход с неверным паролем" {
    Click btnLogin; Type-Text txtLogin "user"; Type-Text pbPassword "wrong"; Click btnSignIn; Close-Dialog "login_error"
}
Step "Регистрация: пароли не совпадают" {
    Click btnGoRegister; Type-Text txtLogin "student"; Type-Text pbPassword "123456"; Type-Text pbConfirm "654321"
    Shot "register"; Click btnRegister; Close-Dialog "register_mismatch"
}
Step "Регистрация" { Type-Text pbConfirm "123456"; Click btnRegister; Close-Dialog; Shot "registered" }
Step "Отзыв" {
    Type-Text txtSearch "Ластик"; Click btnFind; Select-Row lvProducts 0; Click btnDetails 2500
    Select-Combo cbRating 3; Type-Text txtReview "Хорошо стирает, не крошится"; Click btnSendReview; Close-Dialog; Shot "review_added"
}
Step "Выход" { Click btnLogout 2000; Shot "logout" }

# ---------- корзина, заказы, избранное ----------
Step "Гость: В корзину -> вход" {
    Type-Text txtSearch "Карандаш"; Click btnFind; Select-Row lvProducts 0; Click btnAddToCart; Close-Dialog "guest_cart"
}
Step "Вход пользователя" { Type-Text txtLogin "user"; Type-Text pbPassword "User123"; Click btnSignIn 2500; Shot "user_catalog" }
Step "В корзину из каталога" {
    Type-Text txtSearch "Карандаш"; Click btnFind; Select-Row lvProducts 0; Click btnAddToCart; Close-Dialog "added_to_cart"
}
Step "В корзину из карточки (3 шт.)" {
    Type-Text txtSearch "Мармелад"; Click btnFind; Select-Row lvProducts 0; Click btnDetails 2500
    Type-Text txtQuantity "3"; Click btnAddToCart; Close-Dialog; Shot "product_user"
}
Step "Корзина" { Click btnCart 2000; Shot "cart" }
Step "Корзина: плюс" { Select-Row dgCart 0; Click btnPlus 2000; Shot "cart_plus" }
Step "Оформление: сумма меньше 600" { Click btnCheckout 2500; Shot "checkout_small" }
Step "Заказ в ПВЗ" {
    Select-Id rbPickup; Select-Combo cbPickupPoint 1; Click btnConfirm 2500; Close-Dialog "order_created"; Start-Sleep 2; Shot "orders"
}
Step "Купить сейчас: сумма от 600" {
    Click btnCatalog 2500; Type-Text txtSearch "Держатель"; Click btnFind; Select-Row lvProducts 0; Click btnBuyNow 2500
    Select-Id rbDelivery; Type-Text txtAddress "ул. Мира, д. 1, кв. 5"; Shot "checkout_delivery"
    Click btnConfirm 2500; Close-Dialog; Start-Sleep 2
}
Step "История: сначала старые" { Select-Combo cbSort 1; Start-Sleep 1; Shot "orders_old" }
Step "Состав заказа" { Select-Combo cbSort 0; Start-Sleep 1; Select-Row dgOrders 0; Click btnOpen 2500; Shot "order_details" }
Step "Избранное" {
    Click btnCatalog 2500; Type-Text txtSearch "Прихватка"; Click btnFind; Select-Row lvProducts 0
    Click btnAddToFavorite; Close-Dialog; Click btnFavorites 2000; Shot "favorites"
}
Step "Из избранного в корзину" { Select-Row dgFavorites 0; Click btnToCart; Close-Dialog; Start-Sleep 1; Shot "favorites_after" }
Step "Выход пользователя" { Click btnLogout 2000 }

# ---------- админка ----------
Step "Вход администратора" {
    Click btnLogin; Type-Text txtLogin "admin"; Type-Text pbPassword "Admin123"; Click btnSignIn 2500
    Click btnAdmin 3000; Shot "admin_products"
}
Step "Новый товар" {
    Click btnNewProduct; Type-Text txtName "Блокнот A6"; Type-Text txtDescription "Блокнот в клетку, 80 листов."
    Type-Text txtPrice "120"; Select-Combo cbProductCategory 2; Type-Text txtStock "40"; Select-Combo cbImage 8
    Shot "admin_new_product"; Click btnSaveProduct 2000; Close-Dialog "admin_product_saved"; Start-Sleep 1
}
Step "Редактирование товара" {
    Select-Row dgProducts 11; Type-Text txtPrice "260"; Shot "admin_product_edit"; Click btnSaveProduct 2000; Close-Dialog; Start-Sleep 1
    Shot "admin_products_after"
}
Step "Категории" {
    Select-Id tabCategories 1500; Type-Text txtCategoryName "Хобби"; Click btnAddCategory; Close-Dialog; Start-Sleep 1; Shot "admin_categories"
}
Step "ПВЗ" {
    Select-Id tabPickupPoints 1500; Type-Text txtPickupAddress "ул. Новая, д. 8"; Click btnAddPickup; Close-Dialog; Start-Sleep 1
    Shot "admin_pickup"
}
Step "Заказы: смена статуса" {
    Select-Id tabOrders 1500; Select-Row dgAllOrders 0; Select-Combo cbStatus 1; Click btnChangeStatus; Close-Dialog; Start-Sleep 1
    Shot "admin_orders"
}
Step "Заказ глазами админа" { Select-Row dgAllOrders 0; Click btnOpenOrder 2500; Shot "admin_order_details" }
Step "Удаление отзыва" {
    Click btnCatalog 2500; Type-Text txtSearch "Ластик"; Click btnFind; Select-Row lvProducts 0; Click btnDetails 2500
    Select-Row lbReviews 0; Shot "admin_review"; Click btnDeleteReview 1000; Close-Dialog "admin_review_confirm" 6; Start-Sleep 2
    Shot "admin_review_deleted"
}
Step "Каталог после правок" { Click btnCatalog 2500; Shot "catalog_admin" }

Stop-Process -Id $script:proc.Id -Force -ErrorAction SilentlyContinue
Write-Host "Скриншотов: $($script:shot), шагов с ошибкой: $($script:failed)"
