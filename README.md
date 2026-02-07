# Contacts Management System (Project on 3 Tier Architecture)

This project demonstrates a  **3-Tier Architecture** used to power two different user interfaces: a **Windows Forms Desktop App** and a **C# Console Application**.

## 🏗️ Architecture
- **Presentation Layers**: 
  - `ContactsDesktopApp`: GUI for managing contacts.
  - `ContactsConsoleApp`: CLI-based interface.
- **Business Layer**: Shared logic used by both applications.
- **Data Access Layer**: Shared SQL Server communication.

## 📁 Shared Assets
- **ContactsImages**: A shared directory for storing contact profile pictures.

## 📸 Demo

### Desktop Interface (WinForms)
![Desktop Main Screen](demo/demo3.png)
*The main dashboard showing the DataGridView and Context Menu.*

### Add Functionality
![Add Edit Screen](demo/demo1.png)
*Managing contact details and profile pictures.*

### Edit Functionality
![Add Edit Screen](demo/demo2.png)
*Managing contact details and profile pictures.*

### Console Interface
![Console Demo](demo/demo4.png)
*The CLI version showing how the shared Business Layer works in a terminal.*

