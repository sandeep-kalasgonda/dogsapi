# Dogs List Application

This project was built for a technical assignment where the objective is to make a provided dogs list viewable and editable over the internet through an HTTP-accessible interface.

The solution is designed as a production-style submission that prioritizes assignment outcomes:

- Publicly accessible interface over HTTP
- Full create, read, update, and delete functionality
- Persistent storage so changes remain after browser restarts
- Public source code repository with clear usage and deployment documentation

## Assignment Alignment

This implementation directly addresses the scenario and required deliverables:

- A user can browse the list of dogs in a browser
- A user can add new dog entries
- A user can modify existing entries
- A user can delete entries
- Changes are persisted and remain after refresh/restart
- The application is hosted online and reachable through a public URL
- The full solution is maintained in a public GitHub repository

## Key Capabilities

- Browser-accessible web interface
- HTTP API for list operations
- Persistent data handling
- Authentication for protected write operations
- Containerized deployment workflow
- Deployment-ready scripts and documentation

## Public Access Links

- Swagger API: http://65.2.124.240:8080/swagger/index.html
- UI Page: http://65.2.124.240:8080/

## How To Use

1. Open the hosted application URL.
2. View the current dog list.
3. Perform create, update, or delete actions as needed.
4. Refresh or reopen the browser to confirm changes persist.

## Local Run Options

You can run the project locally either with container tooling or directly with the .NET runtime. The repository includes scripts and configuration to support both paths.

## Deployment

The project includes deployment artifacts and scripts for cloud hosting, with the current setup targeting an AWS environment. The deployment flow is documented so reviewers can understand how the live instance is built and published.

### Deployment Process Followed (AWS EC2 + Dockerfile)

1. Provisioned an AWS EC2 instance and configured security group rules to allow inbound traffic on the application port.
2. Connected to the EC2 instance and installed Docker and Docker Compose.
3. Cloned the project repository on the EC2 instance.
4. Built the application container image from the Dockerfile included in this repository.
5. Started the service using Docker Compose with mapped ports and runtime configuration.
6. Mounted persistent storage for application data so CRUD changes survive container restarts.
7. Verified public accessibility by opening both the UI and Swagger endpoints from an external network.

This process ensures the application is internet-accessible, repeatable to deploy, and persistent for data updates.

## High-Level Code Quality Check

- Clear separation of concerns across controllers, services, and models
- REST-style endpoint structure with complete CRUD coverage
- Basic input validation and defensive error handling
- Consistent API response behavior for success and failure cases
- Structured logging to support troubleshooting and operational visibility
- Authentication applied to protected operations
- Thread-safe handling around shared data updates
- Documentation and deployment assets included for reviewer reproducibility

Overall, the implementation is intentionally simple, maintainable, and aligned with assignment expectations.

## Deliverables

- Public GitHub repository with full source code and documentation
- Publicly hosted live application URL
- Build and deployment scripts included in the repository

## Repository

https://github.com/sandeep-kalasgonda/dogsapi

## Notes

This README intentionally stays high-level to reflect assignment requirements and reviewer expectations, focusing on what the solution provides and how it satisfies the brief.
