$ErrorActionPreference = "Stop"
$base = "http://localhost:5000/api"
$script:fail = 0

function Check([string]$name, [bool]$ok, $info = "") {
    if ($ok) { Write-Host "OK   $name" } else { Write-Host "FAIL $name | $info"; $script:fail++ }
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

# --- каталог для гостя ---
$r = Call GET "Product"
Check "Гость видит каталог" ($r.Code -eq 200 -and $r.Data.Count -ge 12) $r.Code
$r = Call GET ("Product?name=" + [uri]::EscapeDataString("кабель"))
Check "Поиск по названию без учёта регистра" ($r.Code -eq 200 -and $r.Data.Count -eq 1 -and $r.Data[0].name -like "Кабель*") ($r.Data | ConvertTo-Json -Depth 3)
$r = Call GET "Product?categoryId=1&maxPrice=60.5"
Check "Фильтр по категории и цене" ($r.Code -eq 200 -and $r.Data.Count -ge 1 -and -not ($r.Data | Where-Object { $_.categoryID -ne 1 -or $_.price -gt 60.5 })) ($r.Data | ConvertTo-Json -Depth 3)
$r = Call GET "Product/8"
Check "Карточка товара со средней оценкой" ($r.Code -eq 200 -and $r.Data.rating -eq 4.5 -and $r.Data.reviewCount -eq 2) ($r.Data | ConvertTo-Json)
Check "Категории" ((Call GET "Category").Data.Count -ge 4)
Check "Активные ПВЗ" ((Call GET "PickupPoint").Data.Count -ge 2)

# --- регистрация и вход ---
$login = "smoke" + (Get-Random -Maximum 1000000)
$r = Call POST "AuthReg/Register" @{ login = $login; password = "Qwerty1"; confirmPassword = "Qwerty2" }
Check "Регистрация: разные пароли -> 400" ($r.Code -eq 400) $r.Data
$r = Call POST "AuthReg/Register" @{ login = $login; password = "Qwerty1"; confirmPassword = "Qwerty1" }
Check "Регистрация -> 201 и токен" ($r.Code -eq 201 -and $r.Data.token) $r.Code
$userToken = $r.Data.token
$r = Call POST "AuthReg/Register" @{ login = $login; password = "Qwerty1"; confirmPassword = "Qwerty1" }
Check "Повторная регистрация -> 409" ($r.Code -eq 409) $r.Code
$hash = (sqlcmd -S "(localdb)\MSSQLLocalDB" -C -d MarketplaceDB -h -1 -W -Q "SET NOCOUNT ON; SELECT PassHash FROM AppUser WHERE Login = '$login'") | Select-Object -First 1
Check "Пароль хранится в виде хеша" ($hash -and $hash.Trim() -ne "Qwerty1" -and $hash.Trim().StartsWith("AQAAAA")) $hash
$r = Call POST "AuthReg/Login" @{ login = $login; password = "wrong" }
Check "Вход с неверным паролем -> 400" ($r.Code -eq 400) $r.Code
$r = Call POST "AuthReg/Login" @{ login = $login; password = "Qwerty1" }
Check "Вход -> 200, роль Пользователь" ($r.Code -eq 200 -and $r.Data.role -eq "Пользователь") ($r.Data | ConvertTo-Json)
$admin = (Call POST "AuthReg/Login" @{ login = "admin"; password = "Admin123" }).Data.token
Check "Вход админа" ([bool]$admin)
Check "Вход user/User123" ((Call POST "AuthReg/Login" @{ login = "user"; password = "User123" }).Code -eq 200)

# --- права ---
Check "Корзина без входа -> 401" ((Call GET "Cart").Code -eq 401)
Check "Все заказы для пользователя -> 403" ((Call GET "Order" $null $userToken).Code -eq 403)
Check "Создание категории пользователем -> 403" ((Call POST "Category" @{ name = "X" } $userToken).Code -eq 403)

# --- корзина и заказ меньше 600 ---
$stockBefore = (Call GET "Product/1").Data.stockQuantity
Check "Добавление в корзину" ((Call POST "Cart" @{ productID = 1; quantity = 2 } $userToken).Code -eq 200)
Check "Изменение количества в корзине" ((Call PUT "Cart/1?quantity=3" $null $userToken).Code -eq 200)
Check "Нельзя положить больше остатка" ((Call PUT "Cart/1?quantity=100000" $null $userToken).Code -eq 400)
Check "Нельзя положить товар без остатка" ((Call POST "Cart" @{ productID = 7; quantity = 1 } $userToken).Code -eq 400)
$cart = (Call GET "Cart" $null $userToken).Data
Check "Корзина: 1 позиция, 3 шт." ($cart.Count -eq 1 -and $cart[0].quantity -eq 3 -and $cart[0].sum -eq $cart[0].price * 3) ($cart | ConvertTo-Json)
$r = Call POST "Order/FromCart" @{ deliveryTypeID = 1; deliveryAddress = "ул. Тестовая, 1" } $userToken
Check "Доставка при сумме < 600 -> 400" ($r.Code -eq 400) $r.Data
$r = Call POST "Order/FromCart" @{ deliveryTypeID = 2; pickupPointID = 1 } $userToken
Check "Заказ из корзины в ПВЗ -> 201" ($r.Code -eq 201) $r.Data
$order1 = $r.Data
Check "Корзина очищена" ((Call GET "Cart" $null $userToken).Data.Count -eq 0)
$stockAfter = (Call GET "Product/1").Data.stockQuantity
Check "Остаток уменьшился на 3" ($stockAfter -eq $stockBefore - 3) "$stockBefore -> $stockAfter"
Check "Пустая корзина -> 400" ((Call POST "Order/FromCart" @{ deliveryTypeID = 2; pickupPointID = 1 } $userToken).Code -eq 400)

# --- купить сразу ---
Check "Неактивный ПВЗ -> 400" ((Call POST "Order/BuyNow" @{ productID = 1; quantity = 1; deliveryTypeID = 2; pickupPointID = 3 } $userToken).Code -eq 400)
Check "Товар с остатком 0 -> 400" ((Call POST "Order/BuyNow" @{ productID = 7; quantity = 1; deliveryTypeID = 2; pickupPointID = 1 } $userToken).Code -eq 400)
Check "Недоступный товар -> 400" ((Call POST "Order/BuyNow" @{ productID = 12; quantity = 1; deliveryTypeID = 2; pickupPointID = 1 } $userToken).Code -eq 400)
Check "Больше остатка -> 400" ((Call POST "Order/BuyNow" @{ productID = 2; quantity = 100000; deliveryTypeID = 2; pickupPointID = 1 } $userToken).Code -eq 400)
Check "Доставка без адреса -> 400" ((Call POST "Order/BuyNow" @{ productID = 10; quantity = 1; deliveryTypeID = 1; deliveryAddress = " " } $userToken).Code -eq 400)
$r = Call POST "Order/BuyNow" @{ productID = 10; quantity = 1; deliveryTypeID = 1; deliveryAddress = "ул. Тестовая, 1" } $userToken
Check "Доставка при сумме >= 600 -> 201" ($r.Code -eq 201) $r.Data
$order2 = $r.Data

# --- цена на момент покупки ---
$p1 = (Call GET "Product/1").Data
$save = @{ name = $p1.name; description = $p1.description; price = 99; categoryID = $p1.categoryID; imagePath = $p1.imagePath; stockQuantity = $p1.stockQuantity; packQuantity = $p1.packQuantity; isAvailable = $p1.isAvailable }
Check "Админ меняет цену" ((Call PUT "Product/1" $save $admin).Code -eq 200)
Check "Новая цена в каталоге" ((Call GET "Product/1").Data.price -eq 99)
$o = (Call GET "Order/$order1" $null $userToken).Data
Check "В старом заказе цена на момент покупки" ($o.items[0].price -eq $p1.price -and $o.total -eq $p1.price * 3) ($o | ConvertTo-Json -Depth 4)
Check "В заказе есть ПВЗ" ($o.destination -eq "ул. Садовая, д. 12" -and $o.statusName -eq "Оформлен") ($o | ConvertTo-Json -Depth 4)
$save.price = $p1.price
Call PUT "Product/1" $save $admin | Out-Null

# --- чужие заказы и история ---
Check "Чужой заказ -> 404" ((Call GET "Order/1" $null $userToken).Code -eq 404)
Check "Админ видит любой заказ" ((Call GET "Order/$order1" $null $admin).Code -eq 200)
Check "Админ видит все заказы" ((Call GET "Order" $null $admin).Data.Count -ge 4)
$new = (Call GET "Order/My?sort=new" $null $userToken).Data
$old = (Call GET "Order/My?sort=old" $null $userToken).Data
Check "История: сначала новые / сначала старые" ($new.Count -eq 2 -and $new[0].id -eq $order2 -and $old[0].id -eq $order1) "new=$($new[0].id) old=$($old[0].id)"

# --- статусы ---
Check "Статусы" ((Call GET "Order/Statuses" $null $admin).Data.Count -eq 6)
Check "Пользователь не меняет статус -> 403" ((Call PATCH "Order/$order1/Status?statusId=5" $null $userToken).Code -eq 403)
Check "Админ меняет статус" ((Call PATCH "Order/$order1/Status?statusId=2" $null $admin).Code -eq 200)
Check "Статус изменился" ((Call GET "Order/$order1" $null $userToken).Data.statusName -eq "В обработке")

# --- отзывы ---
Check "Отзыв без входа -> 401" ((Call POST "Review" @{ productID = 9; rating = 5; text = "guest" }).Code -eq 401)
Check "Оценка 6 -> 400" ((Call POST "Review" @{ productID = 9; rating = 6; text = "bad" } $userToken).Code -eq 400)
$r = Call POST "Review" @{ productID = 9; rating = 2; text = "smoke" } $userToken
Check "Отзыв -> 201" ($r.Code -eq 201) $r.Data
$reviewId = $r.Data
Check "Повторный отзыв -> 409" ((Call POST "Review" @{ productID = 9; rating = 5; text = "again" } $userToken).Code -eq 409)
Call POST "Review" @{ productID = 9; rating = 4; text = "admin" } $admin | Out-Null
$p9 = (Call GET "Product/9").Data
Check "Средняя оценка 3.0" ($p9.rating -eq 3 -and $p9.reviewCount -eq 2) "$($p9.rating) $($p9.reviewCount)"
Check "Гость читает отзывы" ((Call GET "Review/Product/9").Data.Count -eq 2)
Check "Пользователь не удаляет отзыв -> 403" ((Call DELETE "Review/$reviewId" $null $userToken).Code -eq 403)
Check "Админ удаляет отзыв" ((Call DELETE "Review/$reviewId" $null $admin).Code -eq 200)
Check "После удаления оценка 4" ((Call GET "Product/9").Data.rating -eq 4)

# --- избранное ---
Check "В избранное" ((Call POST "Favorite/5" $null $userToken).Code -eq 200)
Check "Повторно в избранное -> 409" ((Call POST "Favorite/5" $null $userToken).Code -eq 409)
Check "Список избранного" ((Call GET "Favorite" $null $userToken).Data.Count -eq 1)
Check "Удаление из избранного" ((Call DELETE "Favorite/5" $null $userToken).Code -eq 200)

# --- админка ---
$r = Call POST "Category" @{ name = "Smoke $login" } $admin
Check "Админ создаёт категорию" ($r.Code -eq 201) $r.Data
Check "Дубль категории -> 409" ((Call POST "Category" @{ name = "Кухня" } $admin).Code -eq 409)
Check "Админ переименовывает категорию" ((Call PUT "Category/$($r.Data)" @{ name = "Smoke2 $login" } $admin).Code -eq 200)
$r = Call POST "PickupPoint" @{ address = "ул. Смоук, 1"; isActive = $false } $admin
Check "Админ создаёт ПВЗ" ($r.Code -eq 201) $r.Data
Check "Неактивный ПВЗ скрыт от покупателя" (-not ((Call GET "PickupPoint").Data | Where-Object { $_.address -eq "ул. Смоук, 1" }))
Check "Админ видит все ПВЗ" ($null -ne ((Call GET "PickupPoint/All" $null $admin).Data | Where-Object { $_.address -eq "ул. Смоук, 1" }))
$newProduct = @{ name = "Smoke товар"; description = ""; price = 10; categoryID = 1; imagePath = "pencil.png"; stockQuantity = 5; packQuantity = $null; isAvailable = $false }
$r = Call POST "Product" $newProduct $admin
Check "Админ создаёт недоступный товар" ($r.Code -eq 201 -and (Call GET "Product/$($r.Data)").Data.isAvailable -eq $false) $r.Data
$newProduct.price = -5
Check "Отрицательная цена -> 400" ((Call POST "Product" $newProduct $admin).Code -eq 400)

Write-Host "Ошибок: $($script:fail)"
exit $script:fail
