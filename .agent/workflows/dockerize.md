---
description: 
---

Create a Docker Compose setup for a PostgreSQL database and a .NET 10 Web API connection string.
Requirements:
- Use an .env file for credentials (DB_USER, DB_PASSWORD, DB_NAME).
- Configure a volume to map a local folder ./db to /docker-entrypoint-initdb.d/ so the database automatically initializes with my schema and seed data on startup.
- Ensure a persistent volume for data.
- Provide a sample .env file and the corresponding C# Connection String for appsettings.json.
- (Optional) Include a quick explanation on how to handle the connection string when running inside vs outside Docker."