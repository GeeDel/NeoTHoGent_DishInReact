import React, { useEffect, useState } from "react";
import FoodContainer from "../components/FoodContainer.jsx";
import Heading from "../components/Heading.jsx";
import axiosInstance from "../Api/api";
import DishContainer from "../components/DishContainer.jsx";
import FunctionButton from "../components/FunctionButton.jsx";
import ButtonDelete from "../components/ButtonDelete.jsx";
import { RiDeleteBinLine } from "react-icons/ri";
import { useNavigate } from "react-router-dom";
//
import { useFormik } from "formik";
import * as Yup from "yup";



export default function DishesPage() {
    // file upload
    const MAX_FILE_SIZE = 3145728 // = 3MB  ander vb 102400; //100KB
    const MAX_COUNT_FILES = 1;
    const supportedFormats = ['image/jpg', 'image/png', 'image/jpeg'];
    //
    const validationSchema = Yup.object().shape({
        dishName: Yup.string().required("Naam voor item is verplicht!"),
        filesToUpload: Yup.mixed().required()
        .test('fileFormat', 'Enkel jpeg,jpg of png', (files) => {
        for( const file of files)
        {
        if (!supportedFormats.includes(file.type))
                return false;
        };
        return true;

        }
    )
        .test('fileSize', 'Het bestand mag niet groter zijn dan 3MB',  (files) => {
        for( const file of files)
        {
            if(file.size <= MAX_FILE_SIZE) 
                return true;
            return false;
        }
        return true;
        }
        )
        .test("fileCount", `Maximum aantel bestanden: ${MAX_COUNT_FILES}`, (files) => {
            return files.length <= MAX_COUNT_FILES;
        })

    });
  // states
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
  }, [endpoint, setDishData]);
  
  const top5 = () => {
    setEndpoint("voedselvoorraad/GerechtenMetTop5Voedsels");
  }

  const showAll = () => {
    setEndpoint("/gerechten");
  }

const addDish = async (values) => {
            // 
            setError(null);

            // Add dish
            const dishPayload = new FormData(); {
            dishPayload.append("GerechtNaam",values.dishName);
            dishPayload.append("GerechtPath", `${values.dishName}/`);
            dishPayload.append("FotoBestandsnaam", values.filesToUpload[0].name);
            dishPayload.append("isVerwijderd", 0);
            };
            for (let i = 0; i < values.filesToUpload.length; i++) {
                dishPayload.append("filesToUpload", values.filesToUpload[i]); // exact naam matchen
            }
 
            try
            {
                const dishResponse = await axiosInstance.postForm("/gerechten", dishPayload,
                        { withCredentials: true }
                    );
                setDishData([...dishData, dishResponse.data]);
        
                // Reset form and close popup
                setShowPopup(false);
                navigate(`/dish/${dishResponse.data.id}`)
               // resetForm();
            } catch(e){
                    console.log(e);
            }
            finally{
                // Reset form and close popup
                formik.resetForm();
            }

    };


 const handleDelete= async (e, dish) => {
       e.stopPropagation;
        try {
            const response =await axiosInstance.delete(`/gerechten/${dish.id}`);
            setDishData([...dishData.filter(fi => fi.id !== dish.id)]);
            setShowDeletePopup(false, setDishToDelete({})); // Close the popup
        } catch (e) {
            console.log("Failed to delete dish:", e.response.data[0]);
            try
            {
            setError(e.response.data[0]);
            }catch(fout)
            {
                console.log(fout);
            }
            fetchDishes();
            setShowDeletePopup(false);
        } 
 }
    const formik = useFormik({
        initialValues: {
            dishName: "",
            filesToUpload: [],
        },
        validationSchema: validationSchema,
        onSubmit: async (values, { resetForm }) => addDish(values, { resetForm })
    });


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
          <FunctionButton key="button-row-top5" title={"Top 5"} onClick={top5} />
          <FunctionButton key="button-row-all" title={"Alle gerechten"} onClick={showAll} />

          <button key="button-row-add" className="add-button" onClick={() => setShowPopup(true)}>Voeg een gerecht toe</button>
      </div>
      {/* Food Containers */}
      <div key="foor-containers" className="food-containers">
        {dishData.length > 0 ? (
          dishData.map((dish) => (
            <DishContainer
              key={`dish_${dish.id}`}
              dishName={dish.gerechtNaam}
              image={dish.fotoBestandsnaam}
              dishId={dish.id}
              onClick={() => navigate(`/dish/${dish.id}`)} 
            >
              <ButtonDelete
                key={`delete_${dish.id}`}
                onClick={(e) => 
                {
                  e.stopPropagation();
                   setDishToDelete(dish);
                  setShowDeletePopup(true);
                }}>
                  <RiDeleteBinLine />
              </ButtonDelete>     
            </DishContainer>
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

            {showPopup && (
              <form method="POST" className="popup" onSubmit={formik.handleSubmit} encType="multipart/form-data">
                  <div className="popup-content">
                      <h2>Voeg een gerecht toe</h2>
                      <label>Naam van het gerecht:</label>
                          <input type="text" name="dishName" value={formik.values.dishName} onChange={formik.handleChange} />
                      <div>{(formik.touched.dishName && formik.errors.dishName) 
                          ? <p style={{color: 'red'}}>{formik.errors.dishName}</p> 
                          : <p className="hidden"></p>}
                      </div>

                      <label
                          htmlFor="filesToUpload" className="text-blue-400">
                              Jouw foto: kies (maximum) één bestand (jpeg, jpg, png) 
                      </label>

                      <input className="text-blue-400"
                          type="file" name="filesToUpload" id="filesToUpload" accept=".jpg,.jpeg,.png"
                          multiple
                          onChange={(e) => 
                              formik.setFieldValue('filesToUpload', e.currentTarget.files) }
                      /> 
                      <div>{(formik.errors.filesToUpload) 
                              ? <p style={{color: 'red'}}>{formik.errors.filesToUpload}</p> 
                              : <p className="hidden"></p>}
                      </div>
                      
                      <div className="popup-buttons">
                          <button onClick={() => {
                              formik.resetForm();
                              setShowPopup(false);
                              setError(null); }}>Annuleer</button>
                          <button type="submit">Voeg toe</button>
                      </div>
                  </div>
              </form>
            )}
      <div>                    
          <FunctionButton key="back-bottom" title=" < Terug" isBackButton={true} />
      </div>    
    </div>
  );
}
