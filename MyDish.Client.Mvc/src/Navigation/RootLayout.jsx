import { Outlet } from 'react-router-dom';
import Sidebar from "../components/Sidebar.jsx"; // Outlet is used to render child routes

const RootLayout = () => {
    return (
        <div className="App">
            <Sidebar /> {/* This is your sidebar or other global UI components */}
            <div className="main-content">
                <Outlet /> {/* This is where child components like MainDashboard, FoodItemsPage, etc., will be rendered */}
            </div>
        </div>
    );
};

export default RootLayout;
