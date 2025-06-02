import React, { useEffect, useState } from "react";
import FoodContainer from "../components/FoodContainer.jsx";
import Heading from "../components/Heading.jsx";
import axiosInstance from "../Api/api";
import DishContainer from "../components/DishContainer.jsx";
import FunctionButton from "../components/FunctionButton.jsx";
import ButtonDelete from "../components/ButtonDelete.jsx";
import { RiDeleteBinLine } from "react-icons/ri";
import { useNavigate } from "react-router-dom";
// identity
// import { userManager } from '../auth/oidcConfig';



export default function DishesPage() {
  const [dishData, setDishData] = useState([]); // State to hold dish data
  const [error, setError] = useState(null); // State to handle potential errors
  const [loading, setLoading] = useState(true); // State to handle loading state
  const navigate = useNavigate();
  //
  const [endpoint, setEndpoint] = useState("/gerechten");
  const [showPopup, setShowPopup] = useState(false);
  const [dishToDelete, setDishToDelete] = useState( {});
  const [showDeletePopup, setShowDeletePopup] = useState(false, setDishToDelete); 
  //
      const fetchDishes = async () => {
      try {

        /* co-pilotconst user = await userManager.getUser();
        const token = user?.access;
        en bij axios get
                    {
              headers: {
              Authorization: `Bearer ${token}`,
              Credentials: true,
              }
            }
        */
        const response = await axiosInstance.get(`${endpoint}`,
           { withCredentials: true }
        ); 
        setDishData(response.data);
      } catch (error) {
        console.error("Error fetching dishes:", error);
        setError(error.response ? error.response.data : "Failed to fetch dishes. Please try again later.");
      } finally {
        setLoading(false);
      }
    };
  useEffect(() => {
    fetchDishes();
  }, [endpoint]);
  
  const top5 = () => {
    setEndpoint("voedselvoorraad/GerechtenMetTop5Voedsels");
  }

  const showAll = () => {

    setEndpoint("/gerechten");
  }
 const handleDelete= async (e, dish) => {
 }

  if (loading) {
    return <div>Loading...</div>; // Display loading message while data is being fetched
  }

  if (error) {
    return <div>Error: {error}</div>; // Display error message if an error occurred
  }

  return (
    <div key="dashboard" className="dashboard">
       <div>                    
          <FunctionButton key="back-top" title=" < Terug" isBackButton={true} />
      </div>
      <Heading subheading="Onze gerechten" />
      <div key="buttons-row" className="buttons-row">
          <FunctionButton key="button-row-1" title={"Top 5"} onClick={top5} />
          <FunctionButton key="button-row-1" title={"Alle gerechten"} onClick={showAll} />

          <button key="button-row-add" className="add-button" onClick={() => setShowPopup(true)}>Voeg een item toe</button>
      </div>
      {/* Food Containers */}
      <div key="foor-containers" className="food-containers">
        {dishData.length > 0 ? (
          dishData.map((dish) => (
            <div key={`div_${dish.id}`}>

            <DishContainer
              key={`dish_${dish.id}`}
              dishName={dish.gerechtNaam}
              image={dish.fotoBestandsnaam}
              dishId={dish.id}>

            </DishContainer>
              <ButtonDelete
                key={`delete_${dish.id}`}
                onClick={(e) => setShowDeletePopup(e, true, setDishToDelete(dish))}>
                  <RiDeleteBinLine />
              </ButtonDelete>             
            </div>
          ))
        ) : (
          <p>Er zijn geen gerechten.</p> 
        )}
      </div>

      {showDeletePopup && (
                <div key="popup" className="popup">
                    <div className="popup-content">
                        <h2>Weet je zeker dat je  {dishToDelete.gerechtNaam} wil wissen?</h2>

                        <div className="popup-buttons">
                            <button onClick={(e) => handleDelete(e,dishToDelete)}>Wis</button>
                            <button onClick={() => {
                                setShowDeletePopup(false);
                                setError(null);
                                } }>Nee</button>
                        </div>
                    </div>
                </div>
            )}
      <div>                    
          <FunctionButton key="back-bottom" title=" < Terug" isBackButton={true} />
      </div>    
    </div>
  );
}
