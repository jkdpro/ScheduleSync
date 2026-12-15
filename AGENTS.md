# ScheduleSync project

## Purpose

Purpose of the project is to create backend and frontend for accessing, caching and presentation of data available for Gdynia public transportation using Tristar public API

## Architecture and deployment

### Frontend

Frontend is Razor Pages consuming APIs provided by the Backend.

### Backend

Backend is modern .NET API and PostgreSQL.
Backend uses EF to handle database.
Best practices regarding safety and authentication need to be implemented.
Backend needs to be ready to serve other frontends (mobile application may be added in further versions).

### Deployment

Development uses local docker containers.
Test version is deployed against Vercel free tier.

## Resources

We are basing on a previous project [ScheduleSyncWinForms](https://github.com/jkdpro/ScheduleSyncWinForms).

There are Tristar-related resources available in [tristar directory](https://github.com/jkdpro/ScheduleSyncWinForms/tree/master/docs/resources/tristar). 
They will be copied to current project (with possible reorganization of md files).

Also first iteration of db structure design is done in ScheduleSyncWinForms.
It is to be ported inside our project. Specific guidelines will be provided ad hoc.

Resources regarding code conventions will be provided following usual Github Copilot md file conventions - TBD.

## Workflow

TBD
 

