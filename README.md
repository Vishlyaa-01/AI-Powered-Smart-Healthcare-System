\# AI-Powered Smart Healthcare Monitoring and Recommendation System



An academic MSc Computer Science project designed to simplify healthcare management through a web-based platform with machine learning-based health assessment and recommendation features.



\## Project Overview



The system provides a centralized platform connecting patients, doctors, hospital managers, and administrators. It supports healthcare-related activities such as appointment booking, medical record management, prescriptions, laboratory reports, and intelligent health recommendations.



\## Key Features



\- \*\*Patient Module:\*\* Registration, login, profile management, appointment booking, medical history, prescriptions, and lab reports.

\- \*\*Doctor Module:\*\* Doctor registration, profile management, appointments, and medical record creation.

\- \*\*Hospital Manager Module:\*\* Hospital registration, doctor management, appointment monitoring, and lab report creation.

\- \*\*Admin Module:\*\* User management and verification of doctors, hospitals, and laboratories.

\- \*\*AI/ML Integration:\*\* Machine learning-based health assessment and recommendation features.

\- \*\*Secure Authentication:\*\* Password hashing, role-based access control, and login attempt protection.

\- \*\*Secure File Handling:\*\* Protected storage and access to uploaded documents.



\## Technology Stack



| Component | Technologies |

|---|---|

| Frontend | ASP.NET Web Forms, HTML, CSS, JavaScript, Bootstrap |

| Backend | C# and .NET Framework |

| Database | MongoDB |

| Machine Learning | Python, Pandas, NumPy, Scikit-learn |

| ML API | Python |

| Development Tools | Visual Studio, MongoDB Compass, VS Code |



\## Project Structure



```text

SmartHealthcareSystem/

├── ArchivedTestPages/

├── SmartHealthcareML/

│   ├── api/

│   ├── data/

│   │   ├── raw/

│   │   └── processed/

│   ├── models/

│   └── src/

├── SmartHealthcareWeb/

│   ├── SmartHealthcareWeb/

│   ├── SmartHealthcareAdminSeeder/

│   ├── SmartHealthcareDoctorSeeder/

│   ├── SmartHealthcareManagerSeeder/

│   └── SmartHealthcarePasswordReset/

└── README.md

```



\## Setup Instructions



\### 1. Prerequisites



\- Windows operating system

\- Visual Studio with ASP.NET and .NET Framework development support

\- MongoDB Server and MongoDB Compass

\- Python 3

\- Git



\### 2. Clone the Repository



```bash

git clone https://github.com/Vishlyaa-01/AI-Powered-Smart-Healthcare-System.git

```



\### 3. Configure MongoDB



\- Start the MongoDB service.

\- Create or configure the `SmartHealthcareDB` database.

\- Configure the following environment variables with your local MongoDB credentials:



```text

SMARTHEALTHCARE\_DB\_USER

SMARTHEALTHCARE\_DB\_PASSWORD

```



Do not hardcode database credentials in source code.



\### 4. Run the Web Application



\- Open `SmartHealthcareWeb.slnx` in Visual Studio.

\- Restore the required NuGet packages.

\- Verify the MongoDB configuration.

\- Build and run the ASP.NET Web Forms application.



\### 5. Run the Machine Learning Module



\- Navigate to the `SmartHealthcareML` directory.

\- Create and activate a Python virtual environment.

\- Install the required Python dependencies.

\- Start the ML API using the instructions and configuration in the `api` directory.



\## Project Purpose



This project demonstrates the integration of web application development, database management, authentication, and machine learning concepts in a healthcare management environment.



\## Disclaimer



This is an academic project developed for educational and demonstration purposes. Its AI/ML recommendations are not a substitute for professional medical diagnosis or treatment.



GitHub: \[Vishlyaa-01](https://github.com/Vishlyaa-01)

