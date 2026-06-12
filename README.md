# Unit Conversion API



ASP.NET Core Web API built using Clean Architecture principles.



This API allows users to convert values between different units of measurement such as length, temperature, and weight.

<img width="1647" height="413" alt="image" src="https://github.com/user-attachments/assets/b3535613-311f-4be8-bbcd-79a3e697c7fe" />


---



## Features



### Unit Conversion



Supports conversion between common units:



#### Length



* Meter → Feet

* Feet → Meter



#### Temperature



* Celsius → Fahrenheit

* Fahrenheit → Celsius



#### Weight



* Kilogram → Pound

* Pound → Kilogram



The design can be extended easily to support additional units and conversion categories in the future.

<img width="1262" height="540" alt="image" src="https://github.com/user-attachments/assets/51b7a806-9173-43b6-8c77-c34cfff800e9" />


---



## Architecture



The project follows a layered architecture to keep the code maintainable and scalable.



```text

API Layer

    ↓

Application Layer

    ↓

Domain Layer

    ↓

Infrastructure Layer

```



### API Layer



Contains Controllers and API-specific configurations.



Responsibilities:



* Handle HTTP requests

* Return standardized responses

* Swagger configuration

* Middleware registration



### Application Layer



Contains business logic, DTOs, service interfaces, and service implementations.



Responsibilities:



* Process conversion requests

* Apply business rules

* Coordinate between API and Infrastructure layers



### Domain Layer



Contains contracts and core abstractions.



Responsibilities:



* Repository interfaces

* Domain models

* Business contracts



### Infrastructure Layer



Contains repository implementations and external dependencies.



Responsibilities:



* Conversion data source

* Repository implementation

* Future database integration



---



## Standard API Response Format



All APIs return a consistent response structure.



Success Response:



```json

{

  "statusCode": 200,

  "success": true,

  "message": "Conversion Successful",

  "data": {}

}

```



Error Response:



```json

{

  "statusCode": 400,

  "success": false,

  "message": "Bad Request",

  "data": null,

  "errors": []

}

```



This makes API integration easier and provides a consistent experience for frontend and backend developers.



---



## Global Exception Handling



A global exception middleware is implemented.



Benefits:



* Centralized exception handling

* Consistent error responses

* Cleaner controller code

* Improved maintainability



Unexpected exceptions are automatically logged and converted into standard API responses.



---



## Request & Response Logging



Every API request and response is logged.



Logged Information:



* Request URL

* HTTP Method

* Request Body

* Response Body

* Status Code

* Execution Time



This helps with debugging and troubleshooting.

```

2026-06-12 11:30:16.021 +05:30 [INF] POST /api/Conversion | 200 | Req: {  "fromUnit": "Meter",  "toUnit": "Feet",  "value": 10} 
| Res: {"statusCode":200,"success":true,"message":"Conversion Successful","data":{"originalValue":10,"fromUnit":"Meter","toUnit":"Feet","convertedValue":32.81},"errors":null}
2026-06-12 11:40:52.135 +05:30 [INF] POST /api/Conversion | 200 | Req: {  "fromUnit": "celsius",  "toUnit": "fahrenheit",  "value": 50} 
| Res: {"statusCode":200,"success":true,"message":"Conversion Successful","data":{"originalValue":50,"fromUnit":"celsius","toUnit":"fahrenheit","convertedValue":122},"errors":null}
```

<img width="1719" height="672" alt="image" src="https://github.com/user-attachments/assets/c32f778f-be71-4e78-bf21-266d45854dd8" />

---




## Serilog Integration



Serilog is used for structured logging.



Features:



* Day-wise log files

* Error logging

* Request/Response logging

* Easy monitoring



Example:



```text

Logs/

 ├── log-2026-06-12.txt

 ├── log-2026-06-13.txt

```



---



## Swagger



Swagger is enabled for API documentation and testing.



Benefits:



* Easy API testing

* Interactive documentation

* Faster development and integration



Swagger UI is available when the application starts.



---



## Sample Request



POST /api/conversion



```json

{

  "fromUnit": "Meter",

  "toUnit": "Feet",

  "value": 10

}

```



---



## Sample Response



```json

{

  "statusCode": 200,

  "success": true,

  "message": "Conversion Successful",

  "data": {

    "originalValue": 10,

    "fromUnit": "Meter",

    "toUnit": "Feet",

    "convertedValue": 32.81

  }

}

```



---



## Run Project Locally



### Clone Repository



```bash

git clone <repository-url>

```



### Navigate to Project



```bash

cd UnitConversionAPI

```



### Restore Packages



```bash

dotnet restore

```



### Run Application



```bash

dotnet run

```



### Open Swagger



```text

https://localhost:<port>/swagger

```



---

