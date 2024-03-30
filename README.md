# Full-Stack Ocarina Studio's test

<p>This is a full-stack project platform that allows users to see leaderboards, it's own routine and register exercises. It's built with a user-friendly front-end and a robust back-end to handle transactions and data management.</p>

### Features
- [x]  Users should be able to manage exercise entries;
- [x]  A user should be able to add a new exercise entry;
- [x]  Exercise entries should contain the following information: Date/time when the exercise was taken; Exercise name (i.e., running, swimming, pull-ups, etc.); Burned calories value (numeric value);
- [x]  In the first screen, a user should see the list of existing exercise entries;
- [x]  Minimum calories burn limit warning per day;
- [x]  The daily minimum threshold of calories burned should be 300, but should be easy to change;
- [x]  Leaderboard for total calories burned for each user;
- [x]  Leaderboard for the number of consecutive days the user has reached the minimum calories burn limit;
- [x]  User authentication/authorization.


## Initializing for the first time

### Clone project
```bash
# Clone the repository
git clone https://github.com/Ocarina-Studio-Challenges/joao-caetano.git
cd joao-caetano
```

### Back-end
```bash
# Access OcarinaFitnessApi folder
cd OcarinaFitnessApi
start OcarinaFitnessApi.sln

# Run Docker Container
docker-compose up -d

# Update database (Package Manager Console)
Update-Database -Context UserIdentityContext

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

<p>Once the server and client are running, you can access the application in your web browser at http://localhost:5152/swagger/index.html and http://localhost:3000.</p>
<p>Also a file with the Postman's Collection can be found on the following link: <a target='_blank' href='https://drive.google.com/drive/folders/1pe888rNdUQuGbI5xbaoJPHGep8YZF9Ct?usp=sharing'> <img align="center" alt="postman" src="https://img.shields.io/badge/Postman-FF6C37?style=for-the-badge&logo=postman&logoColor=white" /></a></p>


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
<a target="_blank" href="https://www.figma.com/file/9vqdgPnHVEAZ3gP4K18gbr/Ocarina-Fitness?type=design&node-id=0%3A1&mode=design&t=S1SselAlU6vtf4yl-1"><p>PROTOTYPE</p></a>
 <img alt="Ocarina Fitness's login page prototype" src="./loginOcarina.png" />

## Minor Improvement Possibilities

- Test writing, both on the back-end and front-end;
- Implement a microservices architecture with the Saga Orchestrated pattern;
- Based on the above item, implement a Broker for communication between services;
- Circuit breaker for service health control;
- Cache control;
- Design Patterns implementation to improve the code architecture;
- Global states for data manipulation on the front-end;
- Composition Pattern to improve the reusability of custom components.

## Tecnologias

<div style="display: inline_block">
  <img align="center" alt="csharp" src="https://img.shields.io/badge/c%23-%23239120.svg?style=for-the-badge&logo=csharp&logoColor=white" />
  <img align="center" alt="dotnet" src="https://img.shields.io/badge/.NET-5C2D91?style=for-the-badge&logo=.net&logoColor=white" />
  <img align="center" alt="swagger" src="https://img.shields.io/badge/-Swagger-%23Clojure?style=for-the-badge&logo=swagger&logoColor=white" />
  <img align="center" alt="react" src="https://img.shields.io/badge/react-%2320232a.svg?style=for-the-badge&logo=react&logoColor=%2361DAFB" />
  <img align="center" alt="tailwind" src="https://img.shields.io/badge/tailwindcss-%2338B2AC.svg?style=for-the-badge&logo=tailwind-css&logoColor=white" />
  <img align="center" alt="next" src="https://img.shields.io/badge/Next-black?style=for-the-badge&logo=next.js&logoColor=white" />
  <img align="center" alt="postgre" src="https://img.shields.io/badge/postgres-%23316192.svg?style=for-the-badge&logo=postgresql&logoColor=white" />
</div>

### Autor

Developed by João Pedro Caetano.

[![Linkedin Badge](https://img.shields.io/badge/João-blue?style=flat-square&logo=Linkedin&logoColor=white&link=https://www.linkedin.com/in/caetanojpo/)](https://www.linkedin.com/in/caetanojpo/)
[![Gmail Badge](https://img.shields.io/badge/-caetanojpo@gmail.com-c14438?style=flat-square&logo=Gmail&logoColor=white&link=mailto:caetanojpo@gmail.com)](mailto:caetanojpo@gmail.com)

