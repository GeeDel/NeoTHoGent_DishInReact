import React, { useState, useEffect } from "react"; 
import axiosInstance from "../Api/api";  
import FoodContainer from '../components/FoodContainer.jsx';  
import '../components/MainDashboard.css';
import Heading from '../components/Heading.jsx';
import DishContainer from "../components/DishContainer.jsx";

const MainDashboard = () => {
    const [foodProducts, setFoodProducts] = useState([]); 
    const [recommendedDishes, setRecommendedDishes] = useState([]); // State for recommended dishes
    const [loading, setLoading] = useState(true);   
    const [dishLoading, setDishLoading] = useState(false); // Loading state for dishes
    const [error, setError] = useState(null);
    const [dishError, setDishError] = useState(null);       
 
    useEffect(() => {
        const fetchFoodProducts = async () => {
            try {
                const response = await axiosInstance.get("/VoedselVoorraad");
                const today = new Date();
                const oneWeekLater = new Date();
                oneWeekLater.setDate(today.getDate() + 1000);

                const filtered = response.data.filter(product => {
                    const d = new Date(product.houdbaarheidsdatum);
                    return d >= today && d <= oneWeekLater;
            });
            setFoodProducts(filtered);
            return filtered;
        } catch (err) {
            setError("Kon voedselproducten niet ophalen.");
            console.error(err);
            return [];
        }
        };

        const fetchRecommendedDishes = async (products) => {
        try {
            setDishLoading(true);
            const allDishes = [];

            for (const product of products) {
                try {
                    const res = await axiosInstance.get(`/VoedselVoorraad/GerechtenMetVoedselItem/${product.voedselItemId}`);
                    const data = res.data;
                    if (Array.isArray(data)) {
                    allDishes.push(...data);
                    } else if (data) {
                    allDishes.push(data);
                    }
                    } catch (err) {
                        console.warn(`Geen gerecht gevonden voor item ${product.voedselItemId}
                            ${err}`);
                    }
                }
                setRecommendedDishes(allDishes);
                if (allDishes.length === 0) {
                    setDishError("Geen gerechten gevonden voor de producten.");
                }
            } catch (err) {
                setDishError("Fout bij het ophalen van gerechten.");
                console.error(err);
            } finally {
               setDishLoading(false);
            }
        };

        const fetchAll = async () => {
            setLoading(true);
            const products = await fetchFoodProducts();
            if (products.length > 0) {
                await fetchRecommendedDishes(products);
            }
                setLoading(false);
        };

        fetchAll();
    }, []);


    if (loading) return <div>Loading...</div>;

    return (
        <div className="dashboard">
            <Heading pagename="Hoofdpagina" subheading="Producten die vervallen binnen de week." />

            {error && <p style={{color: 'red'}}>{error}</p> }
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
                <p style={{color: 'red'}}>{error}</p>                )}
            </div>

            <Heading subheading="Welke gerechten?" />
            <div className="food-containers">
                {dishLoading ? (
                    <div>Laden...</div>
                ) : recommendedDishes.length > 0 ? (
                    recommendedDishes.map(dish => (
                        <DishContainer
                            key={`dish_${dish.id}`}
                            dishId={dish.id}
                            dishName={dish.naam}
                            image={dish.fotoBestandsnaam}
                        />
                    ))
                ) : (
                    <p style={{color: 'red'}}>{dishError}</p>
                )}
            </div>
        </div>
    );
};

export default MainDashboard;
