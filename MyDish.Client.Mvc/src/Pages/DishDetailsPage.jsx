import React, { useState, useEffect } from 'react';
import DishContainer from '../components/DishContainer.jsx';
import axiosInstance from "../Api/api.js"; 
import { useParams, useNavigate } from "react-router-dom";
import Heading from '../components/Heading.jsx'         // '../components/Heading.jsx';
import FoodContainer from '../components/FoodContainer.jsx';
import FunctionButton from '../components/FunctionButton.jsx';

export default function DishDetailsPage() {
    const { dishId } = useParams();  
    const [dish, setDish] = useState(null);  
    const [foodDetails, setFoodDetails] = useState([]);  // Food items used in the dish
    const [foodInStock, setFoodInStock] = useState([]); // Food items in stock
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);

    useEffect(() => {
        const fetchDishAndFoodDetails = async () => {
            try {
                setLoading(true);  

                // Fetch dish details
                const dishResponse = await axiosInstance.get(`/Dish/${dishId}`); 
                setDish(dishResponse.data);
                console.log("Fetched dish details:", dishResponse.data);

                // Fetch food items in stock 
                const foodInStockResponse = await axiosInstance.get(`http://localhost:7298/api/FoodInStock?dishId=${dishId}`);
                const filteredFoodInStock = foodInStockResponse.data.filter(food => food.dishId === parseInt(dishId)); // Filter food items with matching dishId
                setFoodInStock(filteredFoodInStock);
                console.log("Fetched and filtered food in stock:", filteredFoodInStock);
            } catch (error) {
                console.error("Error fetching dish or food details:", error);
                setError("Failed to fetch dish or food details.");
            } finally {
                setLoading(false);  
            }
        };

        fetchDishAndFoodDetails();
    }, [dishId]); 

    if (loading) {
        return <div>Loading...</div>;
    }

    if (error) {
        return <div>{error}</div>;
    }

    return (
        <div className="dashboard">
            <div>
                <FunctionButton title="< Back" isBackButton={true} />
            </div>
            <Heading subheading={dish.name} />
            
            {/* Dish Image */}
            <img 
                style={{ borderRadius: '12px', backgroundColor: 'white', padding: '20px' }} 
                height="300" 
                src={dish.photoLink} 
                alt={`${dish.name}`} 
            />
    
        
            <Heading pagename="" subheading="Ingredients in stock" />
            {/* Render filtered food items in stock */}
            <div className="food-containers">
                {foodInStock.length > 0 ? (
                    foodInStock.map(food => (
                        <FoodContainer
                            key={food.id}
                            foodId={food.id}
                            foodName={food.name}
                            expiryDate={food.expirationDate}
                            image={food.photoLink}
                            quantity={food.quantity}
                            category={food.itemType}
                            stockDate={food.stockDate}
                        />
                    ))
                ) : (
                    <p>No food items in stock for this dish.</p>
                )}
            </div>
        </div>
    );
}
