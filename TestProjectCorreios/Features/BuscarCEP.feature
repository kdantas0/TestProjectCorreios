Feature: Automação Busca CEP

  Scenario: Buscar CEP inválido
    Given que eu acesso o site dos correios
    When eu procuro pelo CEP "80700000"
    And digito o captcha manualmente
    And clico em Buscar
    Then devo ver a mensagem "Dados não encontrado"

  Scenario: Buscar CEP válido
    Given que eu acesso o site dos correios
    When eu procuro pelo CEP "01013-001"
    And digito o captcha manualmente
    And clico em Buscar
    Then devo ver o resultado "Rua Quinze de Novembro - lado ímpar"

  Scenario: Rastreamento de código inválido
    Given que eu acesso a página de rastreamento
    When eu procuro pelo código "SS987654321BR"
    Then devo ver a mensagem "Objeto não encontrado na base de dados dos Correios."
