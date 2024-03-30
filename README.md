# Full-Stack Ocarina Studio's test

<p>This is a full-stack project platform that allows users to see leaderboards, it's own routine and register exercises. It's built with a user-friendly front-end and a robust back-end to handle transactions and data management.</p>

### Features
- [x]  Users should be able to manage exercise entries;
- [x]  A user should be able to add a new exercise entry;
- [x]  Exercise entries should contain the following information:
        1. Date/time when the exercise was taken
        2. Exercise name (i.e., running, swimming, pull-ups, etc.)
        3. Burned calories value (numeric value);
- [x]  In the first screen, a user should see the list of existing exercise entries;
- [x]  Minimum calories burn limit warning per day;
- [x]  The daily minimum threshold of calories burned should be 300, but should be easy to change;
- [x]  Leaderboard for total calories burned for each user;
- [x]  Leaderboard for the number of consecutive days the user has reached the minimum calories burn limit;
- [x]  User authentication/authorization.


## Initializing for the first time

### Back-end
```bash
# Clone the repository
git clone https://github.com/Ocarina-Studio-Challenges/joao-caetano.git

# Access OcarinaFitnessApi folder
cd OcarinaFitnessApi
start OcarinaFitnessApi.sln

# Run Docker Container
docker-compose up -d

# Run Back-end Project with http
```

### Front-end
```bash
# Access ocarinafitnessweb folder
cd ocarinafitnessweb
code .

# Install dependencies
npm i

# Run Front-end Project
npm run dev
```

## Usage

Once the server and client are running, you can access the application in your web browser at http://localhost:5152/swagger/index.html and http://localhost:3000.


### Server technical Info

- C#
- .Net 8.0 (LTS)
- AutoMapper
- Jwt
- EntityFramework
- PostgreSQL
- Identity
- Swagger
- Clean Architecture

### Client technical Info

- React
- TypeScript
- Next.js
- Tailwind
- Iconify
- Figma

## Front-end prototype

<p>This prototype was built with Figma to make the front-end part of the project easier. Ocarina Fitness was the identity chosen with color palletes that best suit the type of company.</p>
![Ocarina Fitness's Login page](./loginPage.png)

## Tecnologias

<div style="display: inline_block">
  <img align="center" alt="java" src="https://img.shields.io/badge/java-%23ED8B00.svg?style=for-the-badge&logo=java&logoColor=white" />
  <img align="center" alt="spring" src="https://img.shields.io/badge/spring-%236DB33F.svg?style=for-the-badge&logo=spring&logoColor=white" />
  <img align="center" alt="swagger" src="https://img.shields.io/badge/-Swagger-%23Clojure?style=for-the-badge&logo=swagger&logoColor=white" />
</div>


