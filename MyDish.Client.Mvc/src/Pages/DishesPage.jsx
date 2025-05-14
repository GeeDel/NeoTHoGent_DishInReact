import React, { useEffect, useState } from "react";
import FoodContainer from "../components/FoodContainer.jsx";
import Heading from "../components/Heading.jsx";
import axiosInstance from "../Api/api";
import DishContainer from "../components/DishContainer.jsx";
import FunctionButton from "../components/FunctionButton.jsx";

export default function DishesPage() {
  const [dishData, setDishData] = useState([]); // State to hold dish data
  const [error, setError] = useState(null); // State to handle potential errors
  const [loading, setLoading] = useState(true); // State to handle loading state

  useEffect(() => {
    const fetchDishes = async () => {
      try {
        const response = await axiosInstance.get("/gerechten"); // Adjust endpoint if needed
        setDishData(response.data);
      } catch (error) {
        console.error("Error fetching dishes:", error);
        setError(error.response ? error.response.data : "Failed to fetch dishes. Please try again later.");
      } finally {
        setLoading(false);
      }
    };
  
    fetchDishes();
  }, []);
  
  if (loading) {
    return <div>Loading...</div>; // Display loading message while data is being fetched
  }

  if (error) {
    return <div>Error: {error}</div>; // Display error message if an error occurred
  }

  return (
    <div className="dashboard">
       <div>                    
          <FunctionButton title=" < Terug" isBackButton={true} />
      </div>
      <Heading subheading="Onze gerechten" />

      {/* Food Containers */}
      <div className="food-containers">
        {dishData.length > 0 ? (
          dishData.map((item) => (
            <DishContainer
              key={item.id}
              dishName={item.gerechtNaam}   
              image={item.fotoBestandsnaam}   //item.photoLink
              dishId={item.id} //dish id's are not foodinstock id's
            />
          ))
        ) : (
          <p>Er zijn geen gerechten.</p> 
        )}
      </div>
      <div>                    
          <FunctionButton title=" < Terug" isBackButton={true} />
      </div>    
    </div>
  );
}
