import React, { useState, useEffect } from 'react';
import DishContainer from '../components/DishContainer.jsx';
import axiosInstance from "../Api/api.js"; 
import { useParams } from "react-router-dom";
import Heading from '../components/Heading.jsx'         // '../components/Heading.jsx';
import FoodContainer from '../components/FoodContainer.jsx';
import FunctionButton from '../components/FunctionButton.jsx';

export default function DishDetailsPage() {
    const { dishId } = useParams();  
    const [dish, setDish] = useState(null);  
 //   const [foodDetails, setFoodDetails] = useState([]);  // Food items used in the dish
 //   const [foodInStock, setFoodInStock] = useState([]); // Food items in stock
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);

    useEffect(() => {
        const fetchDishAndFoodDetails = async () => {
            try {
                setLoading(true);  

                // Fetch dish details
                const dishResponse = await axiosInstance.get(`/gerechten/${dishId}`); 
                setDish(dishResponse.data);
                console.log("Fetched dish details:", dishResponse.data);

                // Fetch food items in stock 
           //     const foodInStockResponse = await axiosInstance.get(`/VoedselVoorraad/${dishId}`);
            //    const filteredFoodInStock = foodInStockResponse.data.filter(food => food.dishId === parseInt(dishId)); // Filter food items with matching dishId
           //     setFoodInStock(filteredFoodInStock);
            //    console.log("Fetched and filtered food in stock:", filteredFoodInStock);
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
const x = dish;
    return (
        <div className="dashboard">
            <div>
                <FunctionButton title="< Terug" isBackButton={true} />
            </div>
            <Heading pagename={dish.gerechtNaam} />
            
            {/* Dish Image */}
            <img 
                style={{ borderRadius: '12px', backgroundColor: 'white', padding: '20px' }} 
                height="300" 
                src={dish.fotoBestandsnaam} 
                alt={`${dish.gerechtNaam}`} 
            />
        
        
            <Heading pagename="" subheading="Ingredienten van het gerecht" />
            {/* Render filtered food items in stock */}
            <div className="food-containers">
                {dish.gerechtIngredienten.length > 0 ? (
                  dish.gerechtIngredienten.map(gig => (
                     <FoodContainer
                            key={gig.id}
                            foodId={gig.id}
                            foodName={gig.voedselItem.voedselItemNaam}
                            image={gig.voedselItem.fotoBestandsnaam}
                            quantity={gig.hoeveelheid}
                            measure={gig.eenheid}
                            category={gig.voedselItem.voedselgroep.voedselgroepNaam}
                            enough= {gig.hoeveelheid <= gig.voedselItem.voedselVoorraad[0]?.hoeveelheid}
                        />
                        
                    ))
                ) : (
                    <p>Er zijn geen producten beschikbaar voor dit gerecht.</p>
                )}
            </div>
                        <div>
                <FunctionButton title="< Terug" isBackButton={true} />
            </div>
        </div>
    );
}
