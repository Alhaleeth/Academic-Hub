# Jamal Mohamed College - Implementation Roadmap

Based on the project specification, the following modules and features are planned for development.

## 1. Academic Module (Core)
- [x] **Attendance System**
    - [x] `Attendance` Model (linked to Student, Course, and Staff)
    - [x] Staff UI: Mark daily attendance for assigned courses
    - [x] Student/Parent UI: View attendance percentage and records
    - [x] Smart Analytics: Low attendance alerts (< 75%)
- [x] **Examination & Marks**
    - [x] `Exam` and `Result` Models
    - [x] Staff UI: Create Exams and Entry Marks
    - [x] Student UI: View report cards and performance trends
    - [ ] Reporting: Export marksheet as PDF/CSV with institutional header

## 2. Administrative Module (Extended)
- [x] **Digital Notice Board**
    - [x] `Notice` Model (Priority, Target Role, Expiry)
    - [x] Admin UI: Post institution-wide or role-specific notices
    - [x] Dashboard integration: Display latest notices with glassmorphism effects
- [x] **Fee Management**
    - [x] `FeeRecord` Model
    - [x] Student UI: View fee status and payment history
    - [x] Admin UI: Record fee payments
    - [ ] Fee Structure Setup (Categories)
    - [ ] Generate Fee Receipt (PDF)

- [x] **Timetable Scheduling**
    - [x] `Timetable` Model
    - [x] UI for managing class schedules by Department/Semester

## 3. Document Management System (DMS)
- [x] **Certificate Requests**
    - [x] `DocumentRequest` Model (TC, Bonafide, special requests)
    - [x] Student UI: Apply for documents
    - [x] Admin Workflow: Verify -> Upload digitally signed PDF -> Complete
    - [x] Tracking: Status updates for requests

## 4. Library Management (New)
- [x] **Book Inventory**
    - [x] `Book` Model (ISBN, Title, Author, Copies)
    - [x] Admin UI: Add/Remove/Edit Books
- [x] **Issue Tracking**
    - [x] `IssueRecord` Model (Student, Book, IssueDate, DueDate, ReturnDate)
    - [x] Admin UI: Issue/Return Books + Fine Calculation
    - [x] Student UI: View borrowed books and fines

## 5. Reports & Analytics (Enhanced)
- [x] **Data Reports**
    - [x] Downloadable Student Directory (CSV)
    - [x] Downloadable Fee Collection Report (CSV)
    - [ ] Export to PDF (Future)
- [x] **Graphical Dashboards**
    - [x] Use Chart.js for Attendance and Performance graphs
    - [x] Real-time counts on Admin dashboard

## 6. Notice Management (Enhanced)
- [x] **Advanced Notices**
    - [x] Upload Circular PDF functionality
- [x] **Premium UI Polish**
    - [x] Subtle micro-animations for interactions
    - [x] Advanced glassmorphism for notice cards
    - [x] Institutional branding in PDF exports

---
*Note: This roadmap is dynamic and will be updated as modules are implemented.*
