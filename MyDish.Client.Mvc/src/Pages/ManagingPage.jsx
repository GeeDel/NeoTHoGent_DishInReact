import React, { useEffect, useState } from "react";
//
import * as Yup from "yup";
import { useFormik } from "formik";
//
import Heading from "../components/Heading.jsx";
import axiosInstance from "../Api/api";
import FunctionButton from '../components/FunctionButton.jsx';
import ButtonDelete from "../components/ButtonDelete.jsx";
import { RiDeleteBinLine } from "react-icons/ri";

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
        var sortedResponse = response.data.sort(vg => vg.voedselgroepNaam);
        setFoodGroupData(sortedResponse);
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
      setError(null);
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
// deleting foodgroup - without popup
const deleteGroup= async (e, group) => {
        e.stopPropagation;
        setError(null);
        try {
            await axiosInstance.delete(`/voedselgroep/${group.id}`);
            setFoodGroupData([...foodGroupData.filter(fi => fi.id !== group.id)]);
        } catch (e) {
            console.log("Failed to delete item:", e.response.data[0]);
            try 
            {
            setError(e.response.data[0]);
            }catch(fout)
            {
                console.log(fout);
            }
            fetchGroupes();
        } 
        // return null;
}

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


  return (
    <div className="dashboard">
      <div>
          <FunctionButton title="< Terug" isBackButton={true} />
      </div>
      <Heading subheading="Beheer" />
      <div>{(error) 
          ? <p style={{color: 'red'}}>{error}</p> 
          : <p className="hidden"></p>}
      </div>
  
      <button className="add-button" onClick={() => setShowPopup(true)}>Voeg een item toe</button>

      <div className="food-containers">
        {foodGroupData.length > 0 ? (
          foodGroupData.map((groep) => (
            <>

              <div className="popup-content-elements" position="absolute" key={groep.id}>{groep.voedselgroepNaam} </div>
                <ButtonDelete
                  key={`delete_${groep.id}`}
                  width="75px"
                  onClick={(e) => deleteGroup(e, groep)}>
                  <RiDeleteBinLine />                           
              </ButtonDelete>
           </>
          ))
        ) : (
          <p>Geen categorieën bescikbaar.</p>
        )}
        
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
                      <button onClick={() => {
                        setError(null);
                        setShowPopup(false);
                      }}>Annuleer</button>
                      <button type="submit">Voeg toe</button>

                  </div>
              </div>
          </form>
       )}
  </div>
  )
}
