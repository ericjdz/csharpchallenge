# ApiAutomationChallenge

## Overview
ApiAutomationChallenge is a .NET console application designed to automate the retrieval and processing of user data from a public API. The application makes asynchronous HTTP GET requests to fetch user information, deserializes the JSON response into structured C# objects, and outputs a summary of the user directory.

## Project Structure
```
ApiAutomationChallenge
├── src
│   ├── Program.cs          # Entry point of the application
│   ├── ApiClient.cs        # Handles HTTP requests to the API
│   ├── Services
│   │   └── UserService.cs  # Processes user data
│   └── Models
│       ├── UserDto.cs      # Represents user data structure
│       └── CompanyDto.cs    # Represents company data structure
├── ApiAutomationChallenge.csproj  # Project file with metadata and dependencies
└── README.md               # Documentation for the project
```

## Setup and Usage

### Prerequisites
- .NET SDK (version 5.0 or later)
- A code editor (e.g., Visual Studio Code)

### Installation
1. Clone the repository or download the project files.
2. Open a terminal and navigate to the project directory.
3. Restore the project dependencies by running:
   ```
   dotnet restore
   ```

### Running the Application
To run the application, execute the following command in the terminal:
```
dotnet run --project src/ApiAutomationChallenge.csproj
```

### Output
The application will output a summary of users retrieved from the API, including their ID, name, email, and company information.

## Contributing
Contributions are welcome! Please feel free to submit a pull request or open an issue for any enhancements or bug fixes.

## License
This project is licensed under the MIT License. See the LICENSE file for more details.