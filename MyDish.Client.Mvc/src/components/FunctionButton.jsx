import React from "react";
import { useNavigate } from "react-router-dom"; // Import useNavigate
import "./FunctionButtonStyle.css";

const FunctionButton = ({ title, onClick, isBackButton = false }) => {
    const navigate = useNavigate(); // Initialize navigation

    const handleClick = () => {
        console.log(`Button "${title}" clicked`);
        if (isBackButton) {
            navigate(-1); // Navigate back if it's a back button
        } else if (onClick) {
            onClick(); // Call the passed onClick handler if it exists
        }
    };

    return (
        <button onClick={handleClick} className="function-button">
            {title}
        </button>
    );
};

export default FunctionButton;
