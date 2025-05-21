import React, { useState, useEffect } from "react";
import { useParams, useNavigate } from "react-router-dom";
import FunctionButton from "../components/FunctionButton.jsx";
import axiosInstance from "../Api/api"; // Import the axios instance
import Heading from "../components/Heading.jsx";

export default function FoodDetailsPage() {
    const { foodId } = useParams();  // Get the foodId from URL
    const navigate = useNavigate();  // To navigate to another page on error or success
    const [foodDetails, setFoodDetails] = useState(null); // State for food details
    const [recommendedDish, setRecommendedDish] = useState(null); // State for recommended dish
    const [showDeletePopup, setShowDeletePopup] = useState(false); // State for delete popup
    const [showUpdatePopup, setShowUpdatePopup] = useState(false); // State for update popup
    const [updatedFood, setUpdatedFood] = useState({}); // State for updated food item
    const [loading, setLoading] = useState(true);  // Loading state for food details
    const [dishLoading, setDishLoading] = useState(true); // Loading state for dish details
    const [dishId, setDishId] = useState(null);  // State for dishId

    // Fetch food details from API when foodId changes
    useEffect(() => {
        const fetchFoodDetails = async () => {
            try {
                setLoading(true);  // Start loading for food
                const response = await axiosInstance.get(`VoedselVorraad/${foodId}`);
                const foodData = response.data;  // Extract food data
                setFoodDetails(foodData);
                console.log("Fetched food details:", foodData); // Log fetched food details

                // Set dishId only after food details are fetched
                if (foodData.dishId) {
                    console.log("Found dishId: ", foodData.dishId);
                    setDishId(foodData.dishId);  // Update dishId state
                } else {
                    console.error("No valid dish ID found.");
                }
            } catch (error) {
                console.error("Error fetching food details:", error);
            } finally {
                setLoading(false);  // Stop loading for food
            }
        };

        fetchFoodDetails();
    }, [foodId]);  // Run this when foodId changes

    // Fetch recommended dish details when dishId changes
    useEffect(() => {
        if (dishId) {
            const fetchDishDetails = async () => {
                try {
                    setDishLoading(true);  // Start loading for dish
                    const response = await axiosInstance.get(`/dish/${dishId}`);
                    setRecommendedDish(response.data);
                    console.log("Fetched recommended dish:", response.data);
                } catch (error) {
                    console.error("Error fetching dish details:", error);
                } finally {
                    setDishLoading(false);  // Stop loading for dish
                }
            };

            fetchDishDetails();
        }
    }, [dishId]);  // Fetch dish details when dishId changes

    // If no food item is found or still loading, show loading message
    if (loading) {
        return <div>Loading food details...</div>;
    }

    // Handle Delete
    const handleDelete = async () => {
        try {
            await axiosInstance.delete(`/FoodInStock/${foodId}`);
            setShowDeletePopup(false); // Close the popup
            navigate("/food-items"); // Redirect back to the food items list page
        } catch (error) {
            console.error("Failed to delete item:", error);
            setShowDeletePopup(false);
            navigate("/not-found");
        }
    };

    // Handle Input Changes for Update
    const handleInputChange = (e) => {
        const { name, value } = e.target;
        setUpdatedFood({ ...updatedFood, [name]: value });
    };

    // Handle Update
    const handleUpdate = async () => {
        const { expirationDate, quantity } = updatedFood;

        const updateData = {
            HoudbaarheidsDatum: expirationDate, // Only update expirationDate and quantity
            Hoeveelheid: quantity, // Only update quantity
        };

        try {
            // Send the updated data to the backend
            await axiosInstance.put(`/VoedselVoorraad/${foodId}`, updateData);

            // Close the update popup after the update is successful
            setShowUpdatePopup(false);
            // Optionally, you can refetch the food details after update if needed
           // const response = await axiosInstance.get(`FoodInStock/${foodId}`);
           // setFoodDetails(response.data); // Update foodDetails with the new data
        } catch (error) {
            console.error("Failed to update item:", error);
            console.error("Error response data:", error.response?.data); // Log error details
            setShowUpdatePopup(false); // Close the popup on error
        }
    };

    return (
        <div className="dashboard">
            <div>
                <FunctionButton title="< Back" isBackButton={true} />
            </div>
            <Heading subheading={`Selected food product - ${foodDetails.name}`} />
            <div className="buttons-row">
                <FunctionButton 
                    title={"Delete Food Item"} 
                    onClick={() => setShowDeletePopup(true)} 
                />
                <FunctionButton 
                    title={"Update Food Item"} 
                    onClick={() => {
                        setUpdatedFood({ quantity: foodDetails.quantity, expirationDate: foodDetails.expirationDate }); // Pre-fill with current details
                        setShowUpdatePopup(true);
                    }} 
                />
            </div>

            {/* Custom Display for Food Information */}
            <div className="food-info-container">
                <div className="food-info">
                <img 
                style={{ borderRadius: '12px', backgroundColor: 'white', padding: '20px'}} 
                height="200" 
                src={foodDetails.photoLink}                 
                
            />
                
                    <div className="food-details">
                        <h3>{foodDetails.name}</h3>
                        <p><strong>Category:</strong> {foodDetails.foodGroupName}</p>
                        <p><strong>Quantity:</strong> {foodDetails.quantity} g</p>
                        <p><strong>Expiration Date:</strong> {foodDetails.expirationDate}</p>
                        <p><strong>Stock Date:</strong> {foodDetails.stockDate}</p>
                        {recommendedDish && (
                            <div>
                                <h4>Recommended Dish:</h4>
                                <p>{recommendedDish.name}</p>
                            </div>
                        )}
                    </div>
                </div>
            </div>

            {showDeletePopup && (
                <div className="popup">
                    <div className="popup-content">
                        <h2>Are you sure you want to delete {foodDetails.foodName}?</h2>
                        <div className="popup-buttons">
                            <button onClick={handleDelete}>Delete</button>
                            <button onClick={() => setShowDeletePopup(false)}>Cancel</button>
                        </div>
                    </div>
                </div>
            )}

            {showUpdatePopup && (
                <div className="popup">
                    <div className="popup-content">
                        <h2>Update Food Item</h2>
                        <label>
                            Expiry Date:
                            <input
                                type="date"
                                name="expirationDate"
                                value={updatedFood.expirationDate || ""}
                                onChange={handleInputChange}
                            />
                        </label>
                        <label>
                            Quantity in grams:
                            <input
                                type="number"
                                name="quantity"
                                value={updatedFood.quantity || ""}
                                onChange={handleInputChange}
                            />
                        </label>
                        <div className="popup-buttons">
                            <button onClick={handleUpdate}>Update</button>
                            <button onClick={() => setShowUpdatePopup(false)}>Cancel</button>
                        </div>
                    </div>
                </div>
            )}

            {showDeletePopup && (
                <div className="popup">
                    <div className="popup-content">
                        <h2>Weet je zeker dat je  wil wissen?</h2>
                        <div className="popup-buttons">
                            <button onClick={handleDelete}>Wis</button>
                            <button onClick={() => setShowDeletePopup(false)}>Annuleer</button>
                        </div>
                    </div>
                </div>
            )}
        </div>
    );
}
