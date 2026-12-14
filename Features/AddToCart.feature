Feature: Add to cart
  Як користувач standard_user
  Я хочу додати товар у кошик
  Щоб мати змогу його придбати

  Scenario: Успішне додавання товару в кошик користувачем standard_user
    Given Користувач відкриває сторінку входу SauceDemo
    When Користувач вводить логін "standard_user" та пароль "secret_sauce"
    And Натискає кнопку "Login"
    Then Відкривається сторінка каталогу товарів
    When Користувач додає товар "Sauce Labs Backpack" у кошик
    Then Лічильник кошика відображає "1"