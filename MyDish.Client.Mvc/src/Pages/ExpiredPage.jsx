import React, { useEffect, useState } from "react";
import axiosInstance from "../Api/api"; // Import axiosInstance
import FoodContainer from "../components/FoodContainer.jsx";
import Heading from "../components/Heading.jsx";
import FunctionButton from "../components/FunctionButton.jsx";
import { useNavigate } from "react-router-dom";


export default function ExpiredPage() {
    const [foodItems, setFoodItems] = useState([]); // State for food items
    const [loading, setLoading] = useState(true);   // Loading state
    const [error, setError] = useState(null);       // Error state


    // Fetch food items from the API
    useEffect(() => {
        const fetchFoodItems = async () => {
            try {
                const response = await axiosInstance.get("/VoedselVoorraad/Vervallijst");//  const response = await axiosInstance.get("FoodInStock"); // Use axiosInstance   Vervallijst
                const expiredItems = response.data.filter(item => {
                    const today = new Date();
                    const expiryDate = new Date(item.expirationDate); // Adjust to match API field
                    return expiryDate < today; // Only keep expired items
                });
                setFoodItems(expiredItems); // Set only expired items
            } catch (error) {
                setError("Failed to fetch food items. Please try again later.");
                console.error("Error fetching food items:", error);
            } finally {
                setLoading(false);
            }
        };

        fetchFoodItems();
    }, []);

    // Sort by food name alphabetically
    const sortByName = () => {
        const sortedItems = [...foodItems].sort((a, b) => 
            a.name.localeCompare(b.name)
        );
        setFoodItems(sortedItems); // Update the state with sorted items
    };

    const sortByCategory = () => {
        const sortedItems = [...foodItems].sort((a, b) => 
            a.foodGroupName.localeCompare(b.foodGroupName)
        );
        setFoodItems(sortedItems); // Update the state with sorted items
    };

    if (loading) {
        return <div>Loading...</div>;
    }

    if (error) {
        return <div>Error: {error}</div>;
    }

    return (
        
            <div className="dashboard">
                    <div>                    
                        <FunctionButton title=" < Back" isBackButton={true} />
                    </div>
                {/* Header */}
                <Heading subheading="Expired food items in stock" />

                {/* Buttons Container */}
                <div className="buttons-row">
                    <FunctionButton title={"Sort by name"} onClick={sortByName} />
                    <FunctionButton title={"Sort by category"} onClick={sortByCategory} />
                </div>
    
                {/* Food Containers */}
                <div className="food-containers">
                    {foodItems.length > 0 ? (
                        foodItems.map((item) => (
                            <FoodContainer
                                key={item.id} // Use a unique key
                                foodName={item.name}
                                expiryDate={item.expirationDate}
                                image={item.photoLink}
                                foodId={item.id}
                                category={item.foodGroupName}
                                foodcontainerClass="food-container"
                                onFoodContainerClick={null}
                            />
                        ))
                    ) : (
                        <p>No expired food items available.</p>
                    )}
                </div>
            </div>
        
    );
    
}
