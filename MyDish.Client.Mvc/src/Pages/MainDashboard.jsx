import React, { useState, useEffect } from "react"; 
import axiosInstance from "../Api/api";  
import FoodContainer from '../components/FoodContainer.jsx';  
import '../components/MainDashboard.css';
import Heading from '../components/Heading.jsx';
import FunctionButton from "../components/FunctionButton.jsx";
import DishContainer from "../components/DishContainer.jsx";

const MainDashboard = () => {
    const [foodProducts, setFoodProducts] = useState([]); 
    const [recommendedDishes, setRecommendedDishes] = useState([]); // State for recommended dishes
    const [loading, setLoading] = useState(true);   
    const [dishLoading, setDishLoading] = useState(false); // Loading state for dishes
    const [error, setError] = useState(null);       
    useEffect(() => {
            fetchFoodProductsAndDishes();
    }, []);

    const fetchFoodProductsAndDishes = async () => {
        try {
            setLoading(true);
            console.log("Fetching food items...");
            const response = await axiosInstance.get("/VoedselVoorraad");  //const response = await axiosInstance.get("/FoodInStock"); 
            const today = new Date();
            const oneWeekLater = new Date();
            oneWeekLater.setDate(today.getDate()+ 1000 ); 
const almostExpiredItems =  response.data.filter(product =>{
    const d = new Date(product.houdbaarheidsdatum);

    return d >= today &&  d <= oneWeekLater;
});
setFoodProducts(almostExpiredItems);
{/*
            const almostExpiredItems = response.data.filter(item => {
                const expiryDate = new Date(item.houdbaarheidsdatum); 
                return expiryDate >= today && expiryDate <= oneWeekLater;
            });
            setFoodProducts(almostExpiredItems);
            console.log(foodProducts)
            // Fetch recommended dishes based on food items
            setDishLoading(true);
            const dishIds = foodProducts.map(item => item.dishId);
            const dishResponse = await axiosInstance.get("/gerechten", { dishIds });
            console.log(dishIds)
            setRecommendedDishes(dishResponse.data); // Update recommended dishes state
*/}
            
        } catch (error) {
            console.error("Error fetching data:", error);
            setError(`Kon geen voorraad of geen gerechten ophalen. Probeer later opnieuw
                Reden: ${error}`);
        } finally {
            setLoading(false);
            setDishLoading(false);
            console.log("Data fetch complete.");
        }
    };


    if (loading) return <div>Loading...</div>;

    return (
        <div className="dashboard">
            <Heading pagename="Hoofdpagina" subheading="Producten die vervallen binnen de week." />

            <div>
                {(error) 
                ? <p style={{color: 'red'}}>{error}</p> 
                : <p className="hidden"></p>}
            </div>
            <div className="food-containers">
                {foodProducts.length > 0 ? (
                    foodProducts.map((product) => {
                       //const { id, name, expirationDate, photoLink, quantity, foodGroupName, stockDate } = item;
                       // oorspronkelijk const { id, name, expirationDate, photoLink, quantity, foodGroupName, stockDate } = item;
                        return (
                            <FoodContainer
                                key={`product_${product.id}`}
                                foodName={product.voedselNaam}
                                foodId={product.Id}
                                expiryDate={product.houdbaarheidsdatum}
                                stockDate = {product.datumInVoorraad}
                                quantity={product.hoeveelheid}
                                measure={product.voedselEenheid}
                                category= {product.voedselgroepNaam}
                                image={product.fotoBestandsnaam}
                                foodcontainerClass="food-container"
                                onFoodContainerClick={null}
                            />
                        );
                    })
                ) : (
                    setError("Geen producten in voorraad die vervallen binnen de week.")
                )}
            </div>

            <Heading subheading="Gerechten in de kijker" />
            <div className="food-containers">
                {dishLoading ? (
                    <div>Laden...</div>
                ) : recommendedDishes.length > 0 ? (
                    recommendedDishes.map(dish => (
                        <DishContainer
                            key={`dish_${dish.id}`}
                            dishId={dish.id}
                            dishName={dish.gerechtNaam}
                            image={dish.fotoBestandsnaam}
                        />
                    ))
                ) : (
                    <p>Geen gerechten gevonden.</p>
                )}
            </div>
        </div>
    );
};

export default MainDashboard;
