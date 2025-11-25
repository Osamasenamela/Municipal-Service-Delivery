# 🏛️ Municipal Service Delivery System

A comprehensive ASP.NET Core web application for managing municipal service requests, budget transparency, and citizen engagement.

## 🌟 Features

### For Citizens
- **Report Issues**: Submit service requests for potholes, water leaks, power faults, and other municipal issues
- **Photo Upload**: Attach photos to provide visual context for issues
- **Track Progress**: Monitor the status of submitted requests in real-time
- **Location Services**: Pinpoint exact locations using GPS coordinates
- **Transparency**: View budget allocations and spending patterns

### For Municipal Staff
- **Dashboard**: Comprehensive overview of all service requests and key metrics
- **Request Management**: Full CRUD operations for service requests
- **Status Tracking**: Update request status, assign staff, and add resolution notes
- **Budget Management**: Track budget allocations, spending, and utilization
- **Analytics**: Performance metrics, trends, and insights
- **Comments System**: Internal and public comments for better communication

### For Transparency
- **Open Data Dashboard**: Public access to budget information and service delivery metrics
- **Real-time Updates**: Live status updates and progress tracking
- **Financial Transparency**: Detailed budget breakdowns and spending analysis

## 🚀 Getting Started

### Prerequisites
- .NET 8.0 SDK
- SQL Server (LocalDB or full instance)
- Visual Studio 2022 or VS Code

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd "Municipal Service Delivery"
   ```

2. **Restore packages**
   ```bash
   dotnet restore
   ```

3. **Update connection string** (if needed)
   - Open `appsettings.json`
   - Update the `DefaultConnection` string to point to your SQL Server instance

4. **Create and run migrations**
   ```bash
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

5. **Run the application**
   ```bash
   dotnet run
   ```

6. **Open in browser**
   - Navigate to `https://localhost:5001` or `http://localhost:5000`

## 📊 Database Schema

### Core Entities
- **ServiceRequest**: Main entity for service requests
- **ServiceRequestImage**: Photo attachments for requests
- **ServiceRequestComment**: Comments and notes
- **MunicipalBudget**: Budget allocations by department
- **BudgetTransaction**: Financial transactions and spending

### Key Features
- **Status Tracking**: Submitted → Under Review → In Progress → Completed
- **Priority Levels**: Low, Medium, High, Critical
- **Issue Types**: Pothole, Water Leak, Power Fault, Street Light, Traffic Signal, Garbage Collection, Other
- **Financial Tracking**: Estimated and actual costs
- **Geographic Data**: Latitude/longitude coordinates for precise location tracking

## 🎯 Use Cases

### Citizen Reporting
1. **Quick Report**: Use the homepage quick action buttons for common issues
2. **Detailed Report**: Fill out the comprehensive form with photos and location data
3. **Track Progress**: Monitor request status and receive updates

### Municipal Management
1. **Dashboard Overview**: Get a bird's-eye view of all operations
2. **Request Processing**: Review, assign, and update service requests
3. **Budget Monitoring**: Track spending and budget utilization
4. **Performance Analysis**: Use analytics to improve service delivery

### Transparency & Accountability
1. **Public Dashboard**: Citizens can view municipal performance metrics
2. **Budget Transparency**: Open access to financial information
3. **Service Metrics**: Public visibility into service delivery statistics

## 🛠️ Technical Stack

- **Framework**: ASP.NET Core 8.0
- **Database**: SQL Server with Entity Framework Core
- **Frontend**: Bootstrap 5, HTML5, CSS3, JavaScript
- **Architecture**: MVC (Model-View-Controller)
- **Authentication**: Session-based (extensible to Identity)

## 📱 Responsive Design

The application is fully responsive and works on:
- Desktop computers
- Tablets
- Mobile phones
- Various screen sizes and orientations

## 🔧 Configuration

### Connection Strings
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=MunicipalServiceDelivery;Trusted_Connection=true;MultipleActiveResultSets=true"
  }
}
```

### Environment Settings
- **Development**: Uses LocalDB for easy setup
- **Production**: Configure for your SQL Server instance
- **File Uploads**: Images stored in `wwwroot/uploads/service-requests/`

## 🚀 Deployment

### Local Development
1. Run `dotnet run` in the project directory
2. Open browser to the displayed URL
3. Start reporting issues and managing requests

### Production Deployment
1. Configure production connection string
2. Set up file storage for image uploads
3. Configure HTTPS and security settings
4. Deploy to your preferred hosting platform

## 📈 Future Enhancements

- **User Authentication**: Implement proper user accounts and roles
- **Email Notifications**: Automated status update emails
- **Mobile App**: Native mobile application
- **API Integration**: RESTful API for third-party integrations
- **Advanced Analytics**: Machine learning insights
- **GIS Integration**: Map-based interface for location selection
- **Workflow Automation**: Automated routing and assignment

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Test thoroughly
5. Submit a pull request

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 🆘 Support

For support and questions:
- Create an issue in the repository
- Contact the development team
- Check the documentation

## 🎉 Acknowledgments

- Built with ASP.NET Core
- UI components from Bootstrap
- Icons from Font Awesome
- Charts from Chart.js

---

**Municipal Service Delivery System** - Bringing transparency and efficiency to municipal services! 🏛️✨
