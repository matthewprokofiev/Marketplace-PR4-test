$base = "http://localhost:5000/api"
$failed = 0

function Check([string]$name, [bool]$ok) {
    if ($ok) {
        Write-Host "OK    $name"
    }
    else {
        Write-Host "FAIL  $name"
        $script:failed++
    }
}

function Call([string]$method, [string]$url, $body = $null, [string]$token = $null) {
    $p = @{ Method = $method; Uri = "$base/$url"; SkipHttpErrorCheck = $true; UseBasicParsing = $true }
    if ($token) { $p.Headers = @{ Authorization = "Bearer $token" } }
    if ($null -ne $body) {
        $p.Body = ($body | ConvertTo-Json -Depth 5)
        $p.ContentType = "application/json; charset=utf-8"
    }
    $resp = Invoke-WebRequest @p
    $data = $null
    if ($resp.Content) {
        try { $data = $resp.Content | ConvertFrom-Json -NoEnumerate } catch { $data = $resp.Content }
    }
    return [pscustomobject]@{ Code = [int]$resp.StatusCode; Data = $data }
}

$r = Call GET "Product"
Check "1. Гость видит каталог" ($r.Code -eq 200 -and $r.Data.Count -ge 12)

$r = Call GET ("Product?name=" + [uri]::EscapeDataString("кабель"))
Check "2. Поиск по названию" ($r.Code -eq 200 -and $r.Data.Count -eq 1)

$r = Call GET "Product?categoryId=1&maxPrice=60"
Check "3. Фильтр по категории и цене" ($r.Code -eq 200 -and $r.Data.Count -ge 1 -and -not ($r.Data | Where-Object { $_.categoryID -ne 1 -or $_.price -gt 60 }))

$login = "test" + (Get-Random -Maximum 1000000)
$r = Call POST "AuthReg/Register" @{ login = $login; password = "Qwerty1"; confirmPassword = "Qwerty2" }
Check "4. Регистрация с разными паролями отклоняется" ($r.Code -eq 400)

$r = Call POST "AuthReg/Register" @{ login = $login; password = "Qwerty1"; confirmPassword = "Qwerty1" }
Check "5. Регистрация нового пользователя" ($r.Code -eq 201 -and $r.Data.token)
$user = $r.Data.token

$r = Call POST "AuthReg/Register" @{ login = $login; password = "Qwerty1"; confirmPassword = "Qwerty1" }
Check "6. Повторная регистрация с тем же логином" ($r.Code -eq 409)

$r = Call POST "AuthReg/Login" @{ login = $login; password = "wrong" }
Check "7. Вход с неверным паролем" ($r.Code -eq 400)

$admin = (Call POST "AuthReg/Login" @{ login = "admin"; password = "Admin123" }).Data.token

Check "8. Корзина недоступна гостю" ((Call GET "Cart").Code -eq 401)
Check "9. Пользователь не видит чужие заказы" ((Call GET "Order" $null $user).Code -eq 403)

$stock = (Call GET "Product/1").Data.stockQuantity
Call POST "Cart" @{ productID = 1; quantity = 2 } $user | Out-Null
$r = Call POST "Order/FromCart" @{ deliveryTypeID = 1; deliveryAddress = "ул. Тестовая, 1" } $user
Check "10. Доставка по адресу при сумме меньше 600 запрещена" ($r.Code -eq 400)

$r = Call POST "Order/FromCart" @{ deliveryTypeID = 2; pickupPointID = 1 } $user
$order = $r.Data
$newStock = (Call GET "Product/1").Data.stockQuantity
$cart = (Call GET "Cart" $null $user).Data
Check "11. Заказ из корзины в ПВЗ, корзина очищена, остаток уменьшен" ($r.Code -eq 201 -and $cart.Count -eq 0 -and $newStock -eq $stock - 2)

$r = Call POST "Order/BuyNow" @{ productID = 12; quantity = 1; deliveryTypeID = 2; pickupPointID = 1 } $user
Check "12. Недоступный товар купить нельзя" ($r.Code -eq 400)

$r = Call POST "Order/BuyNow" @{ productID = 10; quantity = 1; deliveryTypeID = 1; deliveryAddress = "ул. Тестовая, 1" } $user
Check "13. Доставка по адресу при сумме от 600" ($r.Code -eq 201)

$p = (Call GET "Product/1").Data
$save = @{ name = $p.name; description = $p.description; price = 99; categoryID = $p.categoryID; imagePath = $p.imagePath; stockQuantity = $p.stockQuantity; packQuantity = $p.packQuantity; isAvailable = $p.isAvailable }
Call PUT "Product/1" $save $admin | Out-Null
$o = (Call GET "Order/$order" $null $user).Data
Check "14. В старом заказе сохраняется цена на момент покупки" ($o.items[0].price -eq $p.price)
$save.price = $p.price
Call PUT "Product/1" $save $admin | Out-Null

$r = Call POST "Review" @{ productID = 9; rating = 2; text = "test" } $user
Call POST "Review" @{ productID = 9; rating = 4; text = "test" } $admin | Out-Null
$rating = (Call GET "Product/9").Data.rating
$again = Call POST "Review" @{ productID = 9; rating = 5; text = "test" } $user
Check "15. Средняя оценка считается по отзывам, второй отзыв запрещён" ($r.Code -eq 201 -and $rating -eq 3 -and $again.Code -eq 409)

$r = Call PATCH "Order/$order/Status?statusId=2" $null $admin
Check "16. Администратор меняет статус заказа" ($r.Code -eq 200 -and (Call GET "Order/$order" $null $user).Data.statusName -eq "В обработке")

Write-Host ""
Write-Host "Ошибок: $failed"
exit $failed
