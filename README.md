
## Trivia API

A simple trivia API (C#) for retrieving and answering trivia questions.
Includes a basic frontend (React + JavaScript) that interacts with the API, displays trivia questions, and submits answers (at the end of the quiz).

### Build/Run

#### Prerequisites
Make sure you have the following installed:
- .NET SDK 10
- Node.js
- npm

#### The API
To build and run the API, run these commands:
```
cd Trivia
dotnet restore
dotnet build
dotnet run --project Trivia.API
```

#### The frontend
Run these commands:
```
cd trivia-app
npm install
npm run dev
```
Now you can open your browser and go to:
```
http://localhost:5173
```
If the API is running then you should be able to do a quiz.

### Tests
The API has unit tests.
To run the tests, run these commands:
```
cd Trivia
dotnet test
```
