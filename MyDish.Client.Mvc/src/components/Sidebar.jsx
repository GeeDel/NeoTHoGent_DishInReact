import { FiMenu, FiLogOut, FiBox } from 'react-icons/fi';
import LoginOutlinedIcon from '@mui/icons-material/LoginOutlined';
import LogoutOutlinedIcon from '@mui/icons-material/LogoutOutlined';
import { BiDish } from "react-icons/bi";
import { MdFoodBank } from "react-icons/md";
import { FaRegCalendarTimes } from "react-icons/fa";
import './Sidebar.css';
import logo from "../assets/logo.png";
import { useState, useEffect } from "react";
import { LuLeaf } from "react-icons/lu"; // Ensure the path is correct
import { MdOutlineManageAccounts } from "react-icons/md";
import { NavLink } from 'react-router-dom'; // Use NavLink for active styling

// Identity
import { useAuth } from "../auth/AuthContext";
import { login } from "../auth/authService";


function Sidebar() {
    const [isExpanded, setIsExpanded] = useState(true);
    const [autoCollapse, setAutoCollapse] = useState(false);
    const { isAuthenticated, user, login, logout } = useAuth();


   const menuItems = [
        { icon: <FiBox />, text: 'Dashboard', path: '/' },  // originally text: 'Dashboard'
        { icon: <LuLeaf />, text: 'Food Items', path: '/food-items' },
        { icon: <BiDish />, text: 'Dishes', path: 'dishes' },
        { icon: <FaRegCalendarTimes />, text: 'Vervallen', path: '/expired' },
        { icon: <MdFoodBank />, text: 'Voorraad', path: '/products'},
        { icon: <MdOutlineManageAccounts/>, text: 'Beheer', path: '/managing'}
        //{ icon: <FiLogOut />, text: 'Account', path: '/account' }
    ];


    useEffect(() => {
        let timer;
        if (autoCollapse) {
            timer = setTimeout(() => {
                setIsExpanded(false);
                setAutoCollapse(false); // Reset auto-collapse trigger
            }, 1000);
        }
        return () => clearTimeout(timer); // Clean up the timer on unmount or toggle
    }, [autoCollapse]);

    const toggleSidebar = () => {
        setIsExpanded(!isExpanded);
        if (isExpanded) setAutoCollapse(false); // Prevent auto-collapse when manually expanded
    };

    const triggerAutoCollapse = () => {
        setAutoCollapse(true); // Start auto-collapse timer
    };


    return (
        <aside className={`sidebar ${isExpanded ? 'expanded' : 'collapsed'}`}>
            {/* Logo section */}
            <div className="logo-container">
                <img src={logo} alt="Logo" className="logo" />
            </div>

            {/* Menu toggle button */}

            <div className="menu-toggle" onClick={toggleSidebar}>
                <FiMenu />
            </div>

            {/* Menu list */}
            <ul className="menu-list">
                {menuItems.map((item, index) => (
                    <li
                        key={index}
                        className="menu-item"
                        onClick={triggerAutoCollapse} // Start auto-collapse timer on menu click
                    >
                        <NavLink
                            to={item.path}
                            className={({ isActive }) =>
                                `menu-link ${isActive ? "active" : ""}`
                            } 
                        >
                            {item.icon}
                            {isExpanded && <span className="menu-text">{item.text}</span>}
                        </NavLink>
                                 
                    </li>
                ))}
            </ul>
            <div className="menu-list">
                {isAuthenticated ? (
                <div key="user" classname="menu-list">
                    <p>{user?.profile?.name}</p>
                <button onClick={logout}>< LogoutOutlinedIcon />{isExpanded && <span className="menu-text">Afmelden</span>}</button>
                </div>
                ) : (
                
                <button onClick={login}>< LoginOutlinedIcon />{isExpanded && <span className="menu-text">Aanmelden</span>}</button>
                )}
            </div>
        </aside>
    );
}

export default Sidebar;
