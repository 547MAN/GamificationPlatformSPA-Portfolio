# Gamification Platform SPA

A full-stack learning platform that turns course content into interactive quizzes and challenges. Built with **React 19**, **TypeScript**, **ASP.NET Core Web API**, **Entity Framework Core**, and **SQLite**, it includes role-based authentication, quiz authoring and scoring, achievements, leaderboards, and a Hall of Fame.

## About this project

This is a portfolio copy of the team project for ITPE3200 Web Applications (2026H), Subapp 2, shared with the group's permission. It preserves the original `main` branch commit history and contributor attribution. The original team repository remains private.

**Project grade: A** — awarded to the team for the ITPE3200 Web Applications exam project.

### Team

- [547MAN](https://github.com/547MAN)
- [Freyrterje](https://github.com/Freyrterje)
- [Kenihski](https://github.com/Kenihski)

### My contributions (547MAN)

My primary responsibility was **error handling, logging, validation, and API integration** in the SPA.

- Improved input validation and error feedback in React forms and the ASP.NET Core Web API.
- Contributed to structured logging with Serilog and consistent API error handling.
- Worked on frontend and API integration, including handling failed requests.
- Contributed to project documentation covering workflows, validation, error handling, and testing.

The platform's features were developed collaboratively by the team. Individual contributions are reflected in the commit history.

> **Development demo only:** Demo accounts are intentionally seeded for local testing. The Development environment resets and reseeds the SQLite database on startup. Never reuse these demo credentials in a deployed system.

## ITPE3200 Web Applications – Exam Project 2026H, Subapp 2

Gamification Platform is a web application developed as part of the ITPE3200 Web Applications course.

The purpose of the application is to turn course content into interactive challenges and quizzes. Users can create challenges, test their knowledge, receive scores, view previous attempts, earn achievements, and compare results through leaderboards.

This is Subapp 2 of the exam project: a React single-page application (SPA) in `client/` that communicates with an ASP.NET Core Web API in `api/`. Subapp 1 is the same platform built as a server-rendered ASP.NET Core MVC application. The two subapps use separate SQLite databases.

---

## Test Accounts

The application contains several dummy users that can be used to test the functionality of the application.

All dummy users use the same password:

```text
Password123!
```

| Username | Email               | Role          |
| -------- | ------------------- | ------------- |
| admin    | admin@example.com   | Administrator |
| Alice    | alice@example.com   | User          |
| Bob      | bob@example.com     | User          |
| Charlie  | charlie@example.com | User          |
| Emma     | emma@example.com    | User          |
| David    | david@example.com   | User          |

The users Freya, George, Hannah, Isaac, Julia and Kevin are also seeded as normal users with the same password.

The `admin` and `Alice` accounts are the most useful for testing administration and the normal user experience. See [User Roles](#user-roles) for what each role can do.

The database is seeded with challenges, questions, attempts, and other test data so that the main functionality can be tested immediately after starting the application.

> The accounts above are dummy accounts created for development and testing only.

---

## Technologies

### API (`api/`)

- .NET 10.0
- ASP.NET Core Web API
- ASP.NET Core Identity with JWT bearer authentication
- Entity Framework Core
- SQLite
- Serilog

### Client (`client/`)

- React 19 with TypeScript
- Vite
- React Router
- TanStack Query
- React-Bootstrap and Bootstrap

---

## Running the Application

### Requirements

Make sure the following is installed:

- .NET 10.0 SDK
- Node.js 24 and npm

### 1. Start the API

From the `api` directory:

```bash
dotnet restore
dotnet run --launch-profile http
```

The API listens on `http://localhost:5116`.

In the Development environment, the API creates a new JWT signing key each time it starts, so no key needs to be configured. Users therefore have to log in again after the API restarts. Other environments must set `Jwt:Key` to a base64-encoded key of at least 32 random bytes.

### 2. Start the client

Open a second terminal in the `client` directory:

```bash
npm ci
npm run dev
```

Open `http://localhost:5173` in a web browser. During development, Vite forwards requests for `/api`, `/images` and `/uploads` to the API, so no extra configuration is needed.

The dummy accounts listed above can then be used to test the application's functionality.

---

## Main Features

The application includes:

- User registration and login with ASP.NET Core Identity and JWT tokens
- User and administrator roles
- Challenge creation, editing, and deletion
- Question creation, editing, and deletion
- Single-choice, multiple-choice and short-answer questions
- Core and Community challenges
- Draft and published challenges
- Challenge ownership
- Challenge time limits
- Optional answer review after completion
- Automatic quiz scoring
- Challenge attempts and attempt history
- Challenge leaderboards and a total leaderboard
- Achievements with notifications, and a Hall of Fame
- Image uploads, and default images managed by administrators
- Grid and table views for challenges, with search and filtering
- Featured challenges on the home page
- Authorization on both the server and the client
- Logging with Serilog
- Database storage using Entity Framework Core and SQLite

---

## User Roles

The application has two user roles, User and Administrator. Visitors who are not logged in can also use the public parts of the application. Each role can do what the role before it can, plus the following.

### Guest

A visitor who is not logged in can:

- Browse, search and filter published challenges
- View challenge details, leaderboards and the Hall of Fame, including other users' achievements
- Read the About page
- Register a new account and log in

### User

In addition, a logged-in user can:

- Take quizzes and view their scores and previous attempts
- Create, edit and delete their own challenges and questions
- Publish and unpublish their own challenges
- Choose whether answers are shown after completion
- Upload and manage their own images
- Earn achievements

### Administrator

In addition, an administrator can:

- View all users, their details, challenge history and completed attempts
- View all questions
- Manage challenges created by other users
- Create Core challenges and change the type of their own challenges
- Manage achievements and default images

Administrators do not earn achievements or appear on the leaderboards or in the Hall of Fame.

---

## Project Structure

### API

The API follows the same layered structure as Subapp 1:

- `Models` – the entity classes
- `DAL` – the database context, the seeding, and the repositories. Controllers use injected repository interfaces, and the repositories use Entity Framework Core for asynchronous queries.
- `Services` – `ImageService`, which validates and stores images, and `AchievementService`, which checks and awards achievements
- `DTOs` – the data transfer objects that the API receives and returns, instead of sending the entity classes directly to the client.
- `Validation` – custom validation attributes
- `Controllers` – the API endpoints:
  - `AuthController` – registration and login (`api/auth`)
  - `ChallengesController` – challenges and publishing (`api/challenges`)
  - `QuestionsController` – questions in a challenge (`api/challenges/{challengeId}/questions`)
  - `QuizController` – taking quizzes, submitting answers, and viewing attempts (`api/quiz`)
  - `LeaderboardController` – challenge leaderboards and the total leaderboard (`api/leaderboard`)
  - `AchievementController` – achievement progress and management (`api/achievements`)
  - `AchievementNotificationController` – unseen achievement notifications (`api/achievement-notifications`)
  - `HallOfFameController` – the Hall of Fame (`api/hall-of-fame`)
  - `UserImageController` – user images and default images (`api/images`)
  - `UserController` – the user list and user details for administrators (`api/users`)

### Client

The client is organised by feature, with a folder for each area such as `challenges`, `questions`, `quiz`, `leaderboard`, `achievements`, `halloffame`, `images`, `users`, `auth`, and `home`.

HTTP requests are kept in a separate service layer in `client/src/services`, so the components do not call `fetch` directly. `ApiClient` adds the JWT token to each request and turns error responses into readable messages, and each feature has its own service, such as `ChallengeService` and `QuizService`.

Shared components such as the navigation menu, page messages, and the access denied and not found pages are in `client/src/shared`. The TypeScript types for the API data are in `client/src/types`.

---

## Database

The API uses SQLite together with Entity Framework Core.

The database contains relationships between users, challenges, questions, answer options, challenge attempts, submitted answers, achievements, and images.

### Database Seeding

When the API starts in the Development environment, the database is deleted, recreated, and seeded with test data. This ensures that the same test data is available every time the API is started. Changes made while testing are therefore removed when the API restarts.

---

## Validation, Error Handling and Logging

Forms are validated in the client before they are sent, with messages next to the fields. The API validates the input again on the server, using data annotations on the DTOs and checks in the controllers. Server validation errors are returned as problem details, and the client shows their messages in the form.

The client shows a message when a request fails, for example when the API is not running, instead of crashing the page. Authorization is checked in the API, and the client hides or protects pages the user is not allowed to see.

Serilog records controller events, database failures, and HTTP requests in the console and in log files under `api/Logs/`.

GitHub Actions builds the API in Release configuration, installs the npm dependencies, builds the client, and runs ESLint.

---

## Code Structure

The project is split into an ASP.NET Core Web API and a React client. The API separates responsibilities into controllers, DTOs, models, services, validation attributes, and DAL repositories.

Quiz functionality and leaderboard functionality are separated into their own controllers to keep the challenge management code more modular and easier to maintain.

The client is organised by feature, and HTTP requests are kept in a separate service layer instead of being placed directly inside the React components.

Comments in the source code are written in English.

---

## External Code and Inspiration

The project was developed as part of the ITPE3200 Web Applications course.

Course examples, documentation, and external resources have been used as references and inspiration during development.

AI tools have been used as assistance for explanations, debugging, and code suggestions during development.

The code has been reviewed and adapted to the structure and requirements of this project.

---

## Project Status

This is the final exam version of Subapp 2.

The application covers the platform's full functionality: creating and managing challenges and questions, completing quizzes, scoring, attempt history, leaderboards, achievements, the Hall of Fame, and image management. Authentication and roles use ASP.NET Core Identity with JWT tokens.
