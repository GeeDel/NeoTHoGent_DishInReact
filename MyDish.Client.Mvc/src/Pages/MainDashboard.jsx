import React, { useState, useEffect } from "react"; 
import axiosInstance from "../Api/api";  
import FoodContainer from '../components/FoodContainer.jsx';  
import '../components/MainDashboard.css';
import Heading from '../components/Heading.jsx';
import FunctionButton from "../components/FunctionButton.jsx";
import { useNavigate } from "react-router-dom";  
import DishContainer from "../components/DishContainer.jsx";

const MainDashboard = () => {
    const [foodItems, setFoodItems] = useState([]); 
    const [recommendedDishes, setRecommendedDishes] = useState([]); // State for recommended dishes
    const [loading, setLoading] = useState(true);   
    const [dishLoading, setDishLoading] = useState(false); // Loading state for dishes
    const [error, setError] = useState(null);       
    const navigate = useNavigate();  

    useEffect(() => {
        const fetchFoodItemsAndDishes = async () => {
            try {
                console.log("Fetching food items...");
                // TO DO
                const response = await axiosInstance.get("/gerechten");  //const response = await axiosInstance.get("/FoodInStock"); 
                const today = new Date();
                const oneWeekLater = new Date();
                oneWeekLater.setDate(today.getDate() + 7); 

                const almostExpiredItems = response.data.filter(item => {
                    const expiryDate = new Date(item.expirationDate); 
                    return expiryDate >= today && expiryDate <= oneWeekLater;
                });

                setFoodItems(almostExpiredItems);
                console.log(foodItems)
                // Fetch recommended dishes based on food items
                setDishLoading(true);
                const dishIds = foodItems.map(item => item.dishId);
                const dishResponse = await axiosInstance.get("/gerechten", { dishIds });
                console.log(dishIds)
                setRecommendedDishes(dishResponse.data); // Update recommended dishes state
                
            } catch (error) {
                console.error("Error fetching data:", error);
                setError(error.response ? error.response.data : "Failed to fetch food items or dishes.");
            } finally {
                setLoading(false);
                setDishLoading(false);
                console.log("Data fetch complete.");
            }
        };

        fetchFoodItemsAndDishes();
    }, []);

    if (loading) return <div>Loading...</div>;
    if (error) return <div>{error}</div>;

    return (
        <div className="dashboard">
            <Heading pagename="Dashboard" subheading="Food products expiring within a week" />

            <div className="buttons-row">
                <FunctionButton title={"All food in stock"} onClick={() => navigate("/food-items")} />
                <FunctionButton title={"All available recipes"} onClick={() => navigate("/dishes")} />
                <FunctionButton title={"All expired food in stock"} onClick={() => navigate("/expired")} />
            </div>

            <div className="food-containers">
                {foodItems.length > 0 ? (
                    foodItems.map((item) => {
                       const { id, name, expirationDate, photoLink, quantity, foodGroupName, stockDate } = item;
                       // oorspronkelijk const { id, name, expirationDate, photoLink, quantity, foodGroupName, stockDate } = item;
                        return (
                            <FoodContainer
                                key={id} 
                                foodName={name}
                                expiryDate={expirationDate}
                                image={photoLink}
                                foodId={id}
                                category={foodGroupName}
                                quantity={quantity}
                                stockDate={stockDate}
                                foodcontainerClass="food-container"
                               onFoodContainerClick={null}
                            />
                        );
                    })
                ) : (
                    <p>No food items expiring within a week.</p>
                )}
            </div>

            <Heading subheading="Recommended recipes" />
            <div className="food-containers">
                {dishLoading ? (
                    <div>Loading recommended dishes...</div>
                ) : recommendedDishes.length > 0 ? (
                    recommendedDishes.map(dish => (
                        <DishContainer
                            key={dish.id}
                            dishId={dish.id}
                            dishName={dish.name}
                            image={dish.photoLink}
                        />
                    ))
                ) : (
                    <p>No recommended dishes found.</p>
                )}
            </div>
        </div>
    );
};

export default MainDashboard;
