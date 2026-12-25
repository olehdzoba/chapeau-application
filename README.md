# Chapeau Ordering System

A restaurant ordering system for Chapeau, a small French-style restaurant in Zeewolde. It takes orders at the table, passes them to the kitchen and bar, and handles payment.

Built as a team project by students of Inholland University of Applied Sciences.

**Tech:** C#, Windows Forms, Microsoft SQL Server, Docker

<!-- Add a demo GIF, then remove these comment markers:
![App demo](app.gif)
-->

## Features

- **Login:** employees sign in with hashed credentials
- **Tables:** see which are free or occupied, and track running and ready orders
- **Orders:** pick items from the lunch, dinner and drinks menus, add comments and update stock
- **Kitchen and bar:** follow incoming orders and mark them as being prepared or ready
- **Payment:** view the bill with VAT, add tips and feedback, split it or combine payment methods

## Getting started

You need Windows, Visual Studio and Docker Desktop.

1. Rename `.env.example` to `.env` and set `MSSQL_SA_PASSWORD` to a strong password.
2. Rename `ChapeauUI/App.config.example` to `ChapeauUI/App.config` and use the same password in the connection string.
3. From the folder containing `docker-compose.yml`, start the database:

   ```powershell
   docker compose up -d
   ```

   This creates `chapeau-database` and fills it using `scaffold-database.sql`.
4. Open the solution in Visual Studio and run `ChapeauUI`.

> `.env` and `ChapeauUI/App.config` contain credentials, so keep them out of version control.

## Collaborators

- Oleh Dzoba
- Rienat Zhuravlov
- Yusuf Dogan
- Artem Mezentcev