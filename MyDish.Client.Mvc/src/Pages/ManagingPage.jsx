import React, { useEffect, useState } from "react";
import Heading from "../components/Heading.jsx";
import axiosInstance from "../Api/api";
import FunctionButton from '../components/FunctionButton.jsx';
//
import * as Yup from "yup";
import { useFormik } from "formik";

export default function ManagingPage() {
  const [foodGroupData, setFoodGroupData] = useState([]); // State to hold product data
  const [showPopup, setShowPopup] = useState(false);
  const [newGroup, setNewGroup] = useState({
          groupName: "",
      });

  const [loading, setLoading] = useState(true); // State to handle loading state
  const [error, setError] = useState(null); // State to handle potential errors

  // Yup validation
  const validationSchema = Yup.object().shape({
        foodName: Yup.string().required("Naam voor item is verplicht!"),
    });


  useEffect(() => {
    axiosInstance
      .get("/voedselgroep") // Check your actual endpoint
      .then((response) => {
        setFoodGroupData(response.data); // Directly use response.data
        setLoading(false);
      })
      .catch((error) => {
        console.error("Error fetching products:", error);
        setError("Failed to fetch foodgroups. Please try again later.");
        setLoading(false);
      });
  }, []);

    // post form
    const createGroup = async (e) => {
      e.preventDefault();
      const groupToCreate = new FormData();
      groupToCreate.append("VoedselgroepNaam",newGroup.groupName),
      groupToCreate.append("isVerwijderd", 0);

      try{

        const groepResponse =  axiosInstance.postForm(
          "/voedselgroep",groupToCreate,
           { withCredentials: true  }
        );
      } catch(error) {
        console.error("Error creating group:", error);    
      }
      finally{
        setShowPopup(false);
        setNewGroup("");
      }
    };


  const handleInputChange = (e) => {
        const { name, value } = e.target;
        setNewGroup({ ...newGroup, [name]: value });
    };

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
      <Heading subheading="Beheer" />
  
      <button className="add-button" onClick={() => setShowPopup(true)}>Voeg een item toe</button>

      <div className="food-containers">
        <ul>
        {foodGroupData.length > 0 ? (
          foodGroupData.map((groep) => (
            <li key={groep.id}>{groep.voedselgroepNaam}</li>
          ))
        ) : (
          <p>Geen categorieën bescikbaar.</p>
        )}
        
        </ul>
      </div>
      <div>
          <FunctionButton title="< Terug" isBackButton={true} />
      </div>
      {showPopup && (
          <form className="popup" onSubmit={createGroup}>    {/* className="popup"  */}
              <div className="popup-content">
                  <h2>Voeg een categorie toe</h2>
                  <label>
                      Naam:
                      <input type="text" name="groupName" value={newGroup.groupName} placeholder="Naam voor de categorie"
                      onChange={handleInputChange}
                       />
                       {/*
                      className=  "px-4 py-2 block rounded-md border  border-spacing-2"
                      style= {{color: formik.touched.groupName && formik.errors.groupName
                                 ? `::placeholder{color:red}` : `::placeholder {color:black}`}}   */}

                  </label>
                  <div className="popup-buttons">
                      <button onClick={() => setShowPopup(false)}>Annuleer</button>
                      <button type="submit">Voeg toe</button>
                 {/*} <button onClick={createGroup}>Voeg toe</button>  <button type="submit">Voeg toe</button>  */}

                  </div>
              </div>
          </form>
       )}
  </div>
  )
}
