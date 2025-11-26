# 📇 Card Brand Detector API

**Projeto final do Bootcamp DIO + TIVIT --- Desenvolvimento .NET**

Esta API tem como objetivo **identificar a bandeira de um cartão de
crédito** com base no número informado, utilizando expressões regulares
(Regex) para validação dos padrões oficiais de cada bandeira.

## 🚀 Tecnologias Utilizadas

-   **.NET 9**
-   **ASP.NET Web API**
-   **C#**
-   **FluentValidation**
-   **Swagger / OpenAPI**
-   **Regex para identificação de bandeiras**

## 🧠 Funcionalidade Principal

A API recebe um número de cartão e retorna sua **bandeira** caso alguma
correspondência seja encontrada.

Bandeiras suportadas:

-   Visa\
-   MasterCard\
-   American Express\
-   Diners Club\
-   Discover\
-   JCB\
-   enRoute\
-   Voyager\
-   Hipercard\
-   Aura

## 🔍 Endpoint Principal

### POST /detect

**Request**

``` json
{
  "number": "4111 1111 1111 1111"
}
```

**Response**

``` json
{
  "name": "Visa",
  "number": "4111 1111 1111 1111"
}
```

## 🛠️ Detecção

Realizada por Regex específicos para cada bandeira.

