# How to run this Project

## Instructions

- This project is still incomplete as I had enough time only to implement a initial version of the Products API
- Thus, the steps below aren't ideal and will be improved upon when I get more time to do so

## Using Visual Studio

- Select the Docker Composer as the Startup project in Visual Studio
- Start `Docker Compose`
- After it finishes the startup process, terminate the execution
- cd to the WebApi project root
- run dotnet ef database update
- Select `WebApi` as the startup process
- Select `https` and start the execution
- You should be able to use the Products API correctly