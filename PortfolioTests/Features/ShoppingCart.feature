@ui @bdd
Feature: Shopping cart
  As a shop customer
  I want to collect products in a cart and review them
  So that I can buy exactly what I need

  Background:
    Given the user is logged in as "standard_user"

  Scenario: Adding products updates the cart count
    When the user adds "Sauce Labs Backpack" to the cart
    And the user adds "Sauce Labs Bike Light" to the cart
    Then the cart count shows 2

  Scenario: Removing a product on the products page updates the cart count
    Given the user has added "Sauce Labs Backpack" and "Sauce Labs Bike Light" to the cart
    When the user removes "Sauce Labs Bike Light" from the cart
    Then the cart count shows 1

  Scenario: Removing the last product hides the cart count
    Given the user has added "Sauce Labs Backpack" to the cart
    When the user removes "Sauce Labs Backpack" from the cart
    Then the cart count is not shown

  Scenario Outline: The cart lists each product with its price and quantity
    Given the user has added "<product>" to the cart
    When the user opens the cart
    Then the cart contains "<product>" with price "<price>" and quantity 1

    Examples:
      | product             | price  |
      | Sauce Labs Backpack | $29.99 |
      | Sauce Labs Onesie   | $7.99  |

  Scenario: Removing a product in the cart leaves the other products
    Given the user has added "Sauce Labs Backpack" and "Sauce Labs Bike Light" to the cart
    And the user opens the cart
    When the user removes "Sauce Labs Backpack" from the cart
    Then the cart contains only "Sauce Labs Bike Light"
    And the cart count shows 1

  Scenario: Continuing shopping keeps the cart contents
    Given the user has added "Sauce Labs Backpack" to the cart
    And the user opens the cart
    When the user continues shopping
    Then the products page is shown
    And the cart count shows 1

  Scenario: Checkout starts from the cart
    Given the user has added "Sauce Labs Backpack" to the cart
    And the user opens the cart
    When the user proceeds to checkout
    Then the checkout information page is shown
