import React, { useEffect, useState } from "react";
import FoodContainer from "../components/FoodContainer.jsx";
import Heading from "../components/Heading.jsx";
import axiosInstance from "../Api/api";
import FunctionButton from '../components/FunctionButton.jsx';


export default function ProductsPage() {
  const [productData, setProductData] = useState([]); // State to hold product data
  const [error, setError] = useState(null); // State to handle potential errors
  const [loading, setLoading] = useState(true); // State to handle loading state

  useEffect(() => {
    axiosInstance
      .get("/VoedselVoorraad") // Check your actual endpoint
      .then((response) => {
        setProductData(response.data); // Directly use response.data
        setLoading(false);
      })
      .catch((error) => {
        console.error("Error fetching products:", error);
        setError("Failed to fetch products. Please try again later.");
        setLoading(false);
      });
  }, []);

  if (loading) {
    return <div>Loading...</div>;
  }

  if (error) {
    return <div>Error: {error}</div>;
  }

  return (
    <div className="dashboard">
      <div>
          <FunctionButton title="< Terug" isBackButton={true} />
      </div>
      <Heading subheading="Producten in stock" />
      <div className="food-containers">
        {productData.length > 0 ? (
          productData.map((item) => (
            <FoodContainer
              key={item.id}
              foodName={item.voedselNaam}
              foodId={item.voedselId}
              expiryDate={item.houdbaarheidsdatum}
              stockDate = {item.datumInVoorraad}
              quantity={item.hoeveelheid}
              measure={item.voedselEenheid}
              category= {item.voedselgroepNaam}
              image={item.fotoBestandsnaam}
              enough={item.hoeveelheid > 0}
            />
          ))
        ) : (
          <p>Geen producten bescikbaar.</p>
        )}
      </div>
      <div>
            <FunctionButton title="< Terug" isBackButton={true} />
        </div>
    </div>
  );
}
