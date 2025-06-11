import React, { useEffect, useState } from "react";
import axiosInstance from "../Api/api"; // Import axiosInstance
import FoodContainer from "../components/FoodContainer.jsx";
import Heading from "../components/Heading.jsx";
import FunctionButton from "../components/FunctionButton.jsx";


export default function ExpiredPage() {
    const [foodProducts, setFoodProducts] = useState([]); // State for food Products
    const [loading, setLoading] = useState(true);   // Loading state
    const [error, setError] = useState(null);       // Error state


    // Fetch food Products from the API
    useEffect(() => {
        const fetchFoodProducts = async () => {
            try {
                const response = await axiosInstance.get("/VoedselVoorraad/Vervallijst");

                setFoodProducts(response.data); // Set only expired Products
            } catch (error) {
                setError("Kon geen producten ophalen.");
                console.error("Error fetching food Products:", error);
            } finally {
                setLoading(false);
            }
        };

        fetchFoodProducts();
    }, []);

    // Sort by food name alphabetically
    const sortByName = () => {
        const sortedProducts = [...foodProducts].sort((a, b) => 
            a.voedselNaam.localeCompare(b.voedselNaam)
        );
        setFoodProducts(sortedProducts);
    };

    const sortByCategory = () => {
        const sortedProducts = [...foodProducts].sort((a, b) => 
            a.voedselgroepNaam.localeCompare(b.voedselgroepNaam)
        );
        setFoodProducts(sortedProducts);
    };

    if (loading) {
        return <div>Loading...</div>;
    }



    return (
        
            <div className="dashboard">
                    <div>                    
                        <FunctionButton title="Terug" isBackButton={true} />
                    </div>
                {/* Header */}
                <Heading subheading="Producten die vandaag vervallen." />

                <div className="buttons-row">
                    <FunctionButton title={"Sorteer op naam"} onClick={sortByName} />
                    <FunctionButton title={"Sorteer op categorie"} onClick={sortByCategory} />
                </div>
                {error &&
                 <p style={{color: 'red'}}>{error}</p> }
                {/* Food Containers */}
                <div className="food-containers">
                    {foodProducts.length > 0 ? (
                        foodProducts.map((product) => (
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
                                enough={product.hoeveelheid > 0}
                                foodcontainerClass="food-container"
                                onFoodContainerClick={null}
                            />
                        ))
                    ) : (
                        <p></p>
                    )}
                </div>
            </div>
        
    );
    
}
