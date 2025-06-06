import React, { useEffect, useState } from "react";
import FoodContainer from "../components/FoodContainer.jsx";
import Heading from "../components/Heading.jsx";
import FunctionButton from "../components/FunctionButton.jsx";
import axiosInstance from "../Api/api";
import { useNavigate } from "react-router-dom";
import { useFormik } from "formik";
import * as Yup from "yup";
//
import ButtonDelete from "../components/ButtonDelete.jsx";
import ButtonDish from "../components/ButtonDish.jsx";
import { RiDeleteBinLine } from "react-icons/ri";
import { BiDish } from "react-icons/bi";

export default function FoodItemsPage() {
    // file upload
    const MAX_FILE_SIZE = 3145728 // = 3MB  ander vb 102400; //100KB
    const MAX_COUNT_FILES = 1;
    const supportedFormats = ['image/jpg', 'image/png', 'image/jpeg'];
    //
    const validationSchema = Yup.object().shape({
        foodName: Yup.string().required("Naam voor item is verplicht!"),
        unity: Yup.string().required("Geef een eenheidsmaat op!"),
        category: Yup.string("").required("Categorie is verplicht!"),
       // interests: Yup.array().min(1,"Kies minstens één").required("Kies minstens één."),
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
    //
    const [foodItems, setFoodItems] = useState([]);
    const [foodGroups, setFoodGroups] = useState([]);
    const [footItemsDishes, setFootItemsDishes] = useState([]);
    const [showPopup, setShowPopup] = useState(false);
    const [itemToDelete, setItemToDelete] = useState( {});
    const [showDeletePopup, setShowDeletePopup] = useState(false, setItemToDelete); // State for delete popup
    const [itemForDishes, setItemForDishes] = useState({});
    const [showDishesPopup, setShowDishesPopup] = useState(false, setItemForDishes);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);
    //
    const navigate = useNavigate();  // To navigate to another page on error or success


    useEffect(() => {
        fetchFoodItems();
    }, [] );
    //
    const fetchFoodItems = async () => {
        try {
            const response = await axiosInstance.get("/VoedselItems"); //await axiosInstance.get("/FoodInStock");
            setFoodItems(response.data);
            // Get vedselgroepen
            const groepResponse = await axiosInstance.get("/voedselgroep");
            setFoodGroups(groepResponse.data.sort());

        } catch (e) {
            setError(e.response ? e.response.data : "Failed to fetch food items.");
        } finally {
            setLoading(false);
        }
};

    const sortByCategory = () => {
        const sortedItems = [...foodItems].sort((a, b) => a.voedselgroep.voedselgroepNaam
                    .localeCompare(b.voedselgroep.voedselgroepNaam));
        setFoodItems(sortedItems);
    };
    const sortByName = () => {
        const sortedItems = [...foodItems].sort((a, b) => a.voedselItemNaam
                    .localeCompare(b.voedselItemNaam));
        setFoodItems(sortedItems);
    };
{/*}
    const sortByExpiryDate = () => {
        const sortedItems = [...foodItems].sort((a, b) => new Date(a.expirationDate) - new Date(b.expirationDate));
        setFoodItems(sortedItems);
    };
*/}

const addFoodItem = async (values) => {
            // 
            setError(null);
            // als geen voedselgroep is gekozen
            if(values.category == ""){
                // Reset form and close popup
                setShowPopup(false);

                return null;
            }
            const selGroupId = parseInt(values.category);
            const selGroup = foodGroups.find(g => g.id === selGroupId);
            const groupPathElement = selGroup.voedselgroepNaam;
            // Add fooditem
            const foodItemPayload = new FormData(); {
            foodItemPayload.append("VoedselItemNaam",values.foodName);
            foodItemPayload.append("VoedselItemPath", `${groupPathElement}/${values.foodName}`);
            foodItemPayload.append("Eenheid", values.unity);
            foodItemPayload.append("VoedselgroepId", parseInt(values.category));
            foodItemPayload.append("FotoBestandsnaam", values.filesToUpload[0].name);
            foodItemPayload.append("isVerwijderd", 0);
            };
            for (let i = 0; i < values.filesToUpload.length; i++) {
                foodItemPayload.append("filesToUpload", values.filesToUpload[i]); // exact naam matchen
            }
 
            try
            {
                const foodResponse = await axiosInstance.postForm("/voedselitems", foodItemPayload,
                        { withCredentials: true }
                    );
                setFoodItems([...foodItems, foodResponse.data]);
        
                // Reset form and close popup
                setShowPopup(false);
  
               // resetForm();
            } catch(e){
                    console.log(e);
            }
            finally{
                // Reset form and close popup
                setShowPopup(false);
                fetchFoodItems();
            }

    };
    

    const handleDelete= async (e, item) => {
        e.stopPropagation;
        try {
            await axiosInstance.delete(`/voedselitems/${item.id}`);
            setFoodItems([...foodItems.filter(fi => fi.id !== item.id)]);
            setShowDeletePopup(false, setItemToDelete({})); // Close the popup
        } catch (e) {
            console.log("Failed to delete item:", e.response.data[0]);
            try 
            {
            setError(e.response.data[0]);
            }catch(fout)
            {
                console.log(fout);
            }
            fetchFoodItems();
            setShowDeletePopup(false);
            // navigate("/food-items");
        } 
        // return null;
    }

    const handleShowDishes = async (e, item) => {
        try {
            const response = await axiosInstance.get(`/VoedselVoorraad/GerechtenMetVoedselItem/${item.id}`);
            setFootItemsDishes(response.data);

        } catch (e) {
            setError(e.response ? e.response.data : "Failed to fetch dishes for fooditem.");
            setShowDishesPopup(false);
        } finally {
            setLoading(false);
        }

    }

    const formik = useFormik({
        initialValues: {
            foodName: "",
            filesToUpload: [],
            unity: "",
        },
        validationSchema: validationSchema,
        onSubmit: async (values, { resetForm }) => addFoodItem(values, { resetForm })
    });

    if (loading) return <div>Loading...</div>;
    // fo
    return (
        <div className="dashboard">
            <div>
                <FunctionButton title=" < Terug" isBackButton={true} />
            </div>
            <Heading subheading="Producten: algemene eigenschappen" />
            <div className="buttons-row">
                <FunctionButton title={"Sorteer op naam"} onClick={sortByName} />
                <FunctionButton title={"Sorteer op categorie"} onClick={sortByCategory} />

                <button className="add-button" onClick={() => setShowPopup(true)}>Voeg een item toe</button>
            </div>
            {/*-- fout bij wissen    */}
            <div>{(error) 
                ? <p style={{color: 'red'}}>{error}</p> 
                : <p className="hidden"></p>}
            </div>
            <div className="food-containers">
                {foodItems.length > 0 ? (
                    foodItems.map((item) => (
                        <div key={`div_${item.id}`}>
                        <ButtonDelete
                           key={`delete_${item.id}`}

                            onClick={(e) => setShowDeletePopup(e, true, setItemToDelete(item))}>
                                <RiDeleteBinLine />                           
                         </ButtonDelete>
                         <ButtonDish
                            key={`showDish${item.id}`}
                            onClick={(e) => setShowDishesPopup(e, true, setItemForDishes(item))}
                         > <BiDish />
                        </ButtonDish>
                        <FoodContainer
                            key={item.id}
                            foodName={item.voedselItemNaam} 
                            image={item.fotoBestandsnaam}  
                            measure={item.eenheid}
                            voedselgroepId={item.voedselgroepId}
                            category={item.voedselgroep.voedselgroepNaam}
                            foodId={item.id}
                            foodcontainerClass="food-container"
                            onFoodContainerClick={null}
                        >

                        </FoodContainer>


                        </div>
                        
                    ))
                ) : (
                    <p>Geen voedselitems gevonden.</p>
                )}
                <div>
                    <FunctionButton title=" < Terug" isBackButton={true} />
                </div>
            </div>

            {showPopup && (
                <form method="POST" className="popup" onSubmit={formik.handleSubmit} encType="multipart/form-data">
                    <div className="popup-content">
                        <h2>Voeg een item toe</h2>
                        <label>Item naam:</label>
                            <input type="text" name="foodName" value={formik.values.foodName} onChange={formik.handleChange} />
                       <div>{(formik.touched.foodName && formik.errors.foodName) 
                            ? <p style={{color: 'red'}}>{formik.errors.foodName}</p> 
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
                        <label>Eenheid:</label>
                            <input type="text" name="unity" value={formik.values.unity} onChange={formik.handleChange} />
                        <div>{(formik.touched.unity && formik.errors.unity) 
                                        ? <p style={{color: 'red'}}>{formik.errors.unity}</p> 
                                        : <p className="hidden"></p>}
                        </div>
                        <label>Categorie:
                            <select name="category" value={formik.values.category} onChange={formik.handleChange}>
                                    <option key="groupOption_0" value="0">Maak je keuze</option>
                                    {foodGroups.map((s)  => (
                                        <option key={s.id} value= {s.id}>
                                            {s.voedselgroepNaam}
                                        </option>

                                    ))}
                            </select>
                            
                        </label>
                        <div>{(formik.touched.category && formik.errors.category) 
                            ? <p style={{color: 'red'}}>{formik.errors.category}</p> 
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

            {showDeletePopup && (
                <div className="popup">
                    <div className="popup-content">
                        <h2>Weet je zeker dat je {itemToDelete.voedselItemNaam} ( eenheid: {itemToDelete.eenheid}) wil wissen?</h2>

                        <div className="popup-buttons">
                            <button onClick={(e) => handleDelete(e,itemToDelete)}>Wis</button>
                            <button onClick={() => {
                                setShowDeletePopup(false);
                                setError(null);
                                } }>Nee</button>
                        </div>
                    </div>
                </div>
            )}

            {showDishesPopup && (
                <div className="popup">
                    <div className="popup-content">
                        <h2>Gerechten tonen met {itemForDishes.voedselItemNaam} ( eenheid: {itemForDishes.eenheid})?</h2>

                        <div className="popup-buttons">
                            { footItemsDishes.length === 0 &&
                            <button 
                             onClick={(e) => handleShowDishes(e,itemForDishes)}>Ja
                            </button>
                            }
                            { footItemsDishes && (
                                footItemsDishes.map((i) =>
                                <div className="popup-content-elements" key={`dishWithItem_${i.gerechtId}`}>
                                 <a key={`dishLink_${i.gerechtId}`} href={`/dish/${i.gerechtId}`}>{i.naam}</a>
                                </div>
                                )
                                )
                            }
                            <button onClick={() => {
                                setFootItemsDishes([]);
                                setShowDishesPopup(false);
                                setError(null);
                            } }>Nee</button>
                        </div>
                    </div>
                </div>
            )}



        </div>
    );
}
