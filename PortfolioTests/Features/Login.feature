@ui @bdd
Feature: Login to Swag Labs
  As a shop customer
  I want to log in with my account
  So that I can browse and buy products

  Background:
    Given the login page is open

  Scenario: Standard user logs in successfully
    When the user logs in as "standard_user"
    Then the products page is shown

  Scenario Outline: Login is rejected with a clear error message
    When the user logs in as "<username>" with password "<password>"
    Then the error message contains "<error>"

    Examples:
      | username        | password       | error        |
      | locked_out_user | secret_sauce   | locked out   |
      | standard_user   | wrong_password | do not match |
