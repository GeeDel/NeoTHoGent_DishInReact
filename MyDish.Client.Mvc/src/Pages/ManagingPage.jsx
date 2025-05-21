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

  const [loading, setLoading] = useState(true); // State to handle loading state
  const [error, setError] = useState(null); // State to handle potential errors
  
  useEffect(() => {
    fetchGroupes();
  }, []);

  const fetchGroupes = async () =>  {
    axiosInstance
      .get("/voedselgroep")
      .then((response) => {
        setFoodGroupData(response.data);
        setLoading(false);
      })
      .catch((error) => {
        console.error("Error fetching products:", error);
        setError("Failed to fetch foodgroups. Please try again later.");
        setLoading(false);
      });
  };
      // post form
    const createGroup = async (values) => {
      //e.preventDefault();
      const groupToCreate = new FormData();
      groupToCreate.append("VoedselgroepNaam",values.groupName),
      groupToCreate.append("isVerwijderd", 0);

      try{

        const groepResponse =  axiosInstance.postForm(
          "/voedselgroep",groupToCreate,
           { withCredentials: true  }
        );
        fetchGroupes();
      } catch(error) {
        console.error("Error creating group:", error);    
      }
      finally{
        setShowPopup(false);
      }
    };

// formik
    // Yup validation
  const validationSchema = Yup.object().shape({
        groupName: Yup.string().required("Naam voor categorie is verplicht!"),
    });
  const formik = useFormik({
    initialValues: {groupName: ""},
    validationSchema: validationSchema,
    onSubmit: async (values) => createGroup(values)});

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
          <form className="popup" onSubmit={formik.handleSubmit}>
              <div className="popup-content">
                  <h2>Voeg een categorie toe</h2>
                  <label>Naam:</label>
                      
                      <input type="text" name="groupName" value={formik.values.groupName} placeholder="Naam voor de categorie"
                      onChange={formik.handleChange}
                      onBlur={formik.handleBlur}
                       />
                      <div>{(formik.touched.groupName && formik.errors.groupName) 
                            ? <p style={{color: 'red'}}>{formik.errors.groupName}</p> 
                            : <p className="hidden"></p>}
                      </div>

                  <div className="popup-buttons">
                      <button onClick={() => setShowPopup(false)}>Annuleer</button>
                      <button type="submit">Voeg toe</button>

                  </div>
              </div>
          </form>
       )}
  </div>
  )
}
