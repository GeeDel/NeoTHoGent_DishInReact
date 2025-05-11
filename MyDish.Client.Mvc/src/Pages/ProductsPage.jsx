import React, { useEffect, useState } from "react";
import FoodContainer from "../components/FoodContainer.jsx";
import Heading from "../components/Heading.jsx";
import axiosInstance from "../Api/api";

export default function ProductsPage() {
  const [productData, setProductData] = useState([]); // State to hold product data
  const [error, setError] = useState(null); // State to handle potential errors
  const [loading, setLoading] = useState(true); // State to handle loading state

  useEffect(() => {
    axiosInstance
      .get("/products") // Check your actual endpoint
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
      <Heading subheading="Available Products" />
      <div className="food-containers">
        {productData.length > 0 ? (
          productData.map((item) => (
            <FoodContainer
              key={item.id}
              foodName={item.name}
              expiryDate={item.expiryDate}
              image={item.photoLink}
            />
          ))
        ) : (
          <p>No products available.</p>
        )}
      </div>
    </div>
  );
}
