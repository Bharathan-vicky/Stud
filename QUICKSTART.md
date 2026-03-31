# Quick Start Guide

## Prerequisites Check
- [ ] Microsoft SQL Server 18.12.1 installed
- [ ] .NET 6 SDK installed
- [ ] Node.js (v14+) installed
- [ ] Angular CLI installed globally

## Step 1: Database Setup
1. Open SQL Server Management Studio
2. Open `database_setup.sql`
3. Run the script to create the database and table
4. Verify: Run `SELECT * FROM Students;` to confirm setup

## Step 2: Start API Server
```bash
cd StudentAPI
dotnet restore
dotnet run
```
✓ API should be running on http://localhost:5000

## Step 3: Start Angular Frontend
Open a new terminal:
```bash
cd StudentAngularApp
npm install
npm start
```
✓ Angular should be running on http://localhost:4200

## Step 4: Use Application
1. Open browser to http://localhost:4200
2. Click "Add Student" to create new records
3. View all students in the list
4. Edit or delete students as needed

## Troubleshooting

### API won't start
- Check SQL Server is running
- Update connection string in `appsettings.json` if needed
- Run `dotnet restore` before `dotnet run`

### Angular shows CORS errors
- Ensure API is running on port 5000
- Check API CORS policy in Program.cs allows `http://localhost:4200`

### Database won't create
- Verify SQL Server instance name in connection string
- Check Windows authentication is enabled
- Run database_setup.sql manually if auto-creation fails

### Form validation not working
- Clear browser cache
- Rebuild Angular: `ng build`
- Check browser console for errors (F12)
