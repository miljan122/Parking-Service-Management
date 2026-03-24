# 🅿️ Parking Service Ticket Management

A professional C# Windows Forms application designed to automate the process of issuing and managing parking tickets. Features automated ticket generation, price calculation, and real-time database tracking.

## 🚀 Key Features
- **Ticket Generation:** Quick entry for vehicle registration and automated timestamping.
- **Price Calculation:** Dynamic calculation based on parking duration and zone rates.
- **Search & Reports:** Advanced filtering of issued tickets by license plate or date.
- **Database Integration:** Reliable data storage using SQL Server and ADO.NET.

## 🛠 Tech Stack
- **Language:** C# (Windows Forms)
- **Database:** SQL Server (ADO.NET)
- **Tools:** Visual Studio, SSMS

## 📸 Project Gallery

<table>
  <tr>
    <td><img src="https://github.com/user-attachments/assets/547a23ce-8be4-4992-9ed4-49bf1737385f" width="450"></td>
    <td><img src="https://github.com/user-attachments/assets/5c879f8e-762d-4f75-ae08-4cf82e94cbdf" width="450"></td>
  </tr>
  <tr>
    <td><img src="https://github.com/user-attachments/assets/13ea2859-27a4-4b57-a232-f776540b0294" width="450"></td>
    <td><img src="https://github.com/user-attachments/assets/729c9e40-cc79-4f81-a245-effd0169465e" width="450"></td>
  </tr>
  <tr>
    <td><img src="https://github.com/user-attachments/assets/1a2e4ae3-f8d4-4420-a718-903f5079e8fb" width="450"></td>
    <td><img src="https://github.com/user-attachments/assets/06d5e7fe-b669-4734-9655-49b382bb6a2c" width="450"></td>
  </tr>
  <tr>
    <td><img src="https://github.com/user-attachments/assets/e27103c5-48a1-460a-a067-25d28173c07e" width="450"></td>
    <td><img src="https://github.com/user-attachments/assets/d28a4fc7-5394-4e0f-a7d1-25ba4c8ba2ae" width="450"></td>
  </tr>
  <tr>
    <td><img src="https://github.com/user-attachments/assets/577c46b5-011b-42fa-ad0a-5f438315fca1" width="450"></td>
    <td><img src="https://github.com/user-attachments/assets/edaa0c45-8331-4f05-b62d-51b78db7a39b" width="450"></td>
  </tr>
</table>

## 📋 Installation & Setup
1. **Clone the repository** to your local machine.
2. **Database Setup:** Run the `parking_db_setup.sql` script in your SQL Server.
3. **Configuration:** Update the connection string in your `App.config` file to match your local server:

```xml
<connectionStrings>
    <add name="ParkingDbConnectionString" 
         connectionString="Data Source=YOUR_SERVER_NAME;Initial Catalog=ParkingServices;Integrated Security=True;TrustServerCertificate=True" 
         providerName="System.Data.SqlClient" />
</connectionStrings>
