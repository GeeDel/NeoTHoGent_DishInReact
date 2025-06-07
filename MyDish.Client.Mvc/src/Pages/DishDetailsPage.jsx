import React, { useState, useEffect } from 'react';
import axiosInstance from "../Api/api.js"; 
import { useParams } from "react-router-dom";
import Heading from '../components/Heading.jsx'         // '../components/Heading.jsx';
import FoodContainer from '../components/FoodContainer.jsx';
import FunctionButton from '../components/FunctionButton.jsx';
import { useNavigate } from "react-router-dom";
import { useFormik } from "formik";
import * as Yup from "yup";
//
import ButtonDelete from "../components/ButtonDelete.jsx";
import { RiDeleteBinLine } from "react-icons/ri";

export default function DishDetailsPage() {
    
    const { dishId } = useParams();  
    const [dish, setDish] = useState();
    const [foodItems, setFoodItems] = useState([]);
    const [ingredienten, setIngredienten] = useState([]);
    //
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);

    //
    const [showForm, setShowForm] = useState(false);
    const [showFormPrepare, setShowFormPrepare] = useState(false);
    const [ingredientToDelete, setIngredientToDelete] = useState( {});
    const [showDeletePopup, setShowDeletePopup] = useState(false, setIngredientToDelete);
    //
    const navigate = useNavigate();
    //
    const validationSchema = Yup.object().shape({
        quantity: Yup.string().required("Hoeveelheid is verplicht!"),
        item: Yup.string("").required("Item is verplicht!"),
    });
    //
    const validationPrepareSchema = Yup.object().shape({
        quantity: Yup.string().required("Hoeveelheid is verplicht!"),
    });
    //
    useEffect ( () => {
        getDishAndFoodDetails();
    } , [ingredienten]);
    

    const getDishAndFoodDetails = async () => {
        try {
            setLoading(true);  

            // Fetch dish details
            const dishResponse = await axiosInstance.get(`/gerechten/${dishId}`); 
            setDish(dishResponse.data);
            const itemResponse = await axiosInstance.get("/VoedselItems");
            setFoodItems(itemResponse.data);
            // Fetch food items in stock 
        //     const foodInStockResponse = await axiosInstance.get(`/VoedselVoorraad/${dishId}`);
        //    const filteredFoodInStock = foodInStockResponse.data.filter(food => food.dishId === parseInt(dishId)); // Filter food items with matching dishId
        //     setFoodInStock(filteredFoodInStock);
        //    console.log("Fetched and filtered food in stock:", filteredFoodInStock);
        } catch (error) {
            console.error("Error fetching dish or food details:", error);
            setError("Kon gerecht of ingrediënten niet ophalen.");
        } finally {
            setLoading(false);  
        }
    };
    //
    const addIngredient = async (values) => {
        try{
                const itemId = parseInt(values.item);
                const eenheid = foodItems.find(v => v.id === itemId).eenheid;
                const foodItemPayload = new FormData();
                foodItemPayload.append("Hoeveelheid",values.quantity),
                foodItemPayload.append("Eenheid",eenheid),
                foodItemPayload.append("VoedselItemId",parseInt(itemId)),
                foodItemPayload.append("GerechtId",parseInt(dish.id)),
                foodItemPayload.append("isVerwijderd", 0);
                const foodResponse = await axiosInstance.postForm("/ingredienten", foodItemPayload,
                        { withCredentials: true }
                    );        
                // Reset form and close popup
                setIngredienten([...ingredienten, foodResponse.data.ingredienten]);
                setShowForm(false);

                formik.resetForm();
        } catch {
            console.log(error);
        }
        finally {
            setShowForm(false);
        }
    };


    const handleDelete= async (e, id) => {
        e.stopPropagation;
        try {
            await axiosInstance.delete(`/ingredienten/${id}`);
            setShowDeletePopup(false, setIngredientToDelete({})); // Close the popup
            getDishAndFoodDetails();
            navigate(`/dish/${dish.id}`); // Redirect back to the food items list page
        } catch (error) {
         //   console.error("Failed to delete item:", error);
            setShowDeletePopup(false);
            setError(error);
            //navigate("/not-found");
        }
        return null;
    }
    const formik = useFormik({
        initialValues: {
            quantity: "",
            item: "0",
        },
        validationSchema: validationSchema,
        onSubmit: async (values) => addIngredient(values),
    });
    const formikPrepare = useFormik({
        initialValues: {
            quantity: ""
        },
        validationSchema: validationPrepareSchema,
        onSubmit: async (values) => maak(values),
    });


    const maak = async  (values) => {
        try {
            setError(null);
            // Make x times a dish
            const preparePayload = new FormData();
            preparePayload.append("aantalPorties",values.quantity);
            const response = await axiosInstance.postForm(`/gerechten/${dishId}/Bereid`, preparePayload);
        } catch (e) {
            setError(e.response ? e.response.data : "Kon gerecht niet ophalen.");
        } finally {
            setShowFormPrepare(false);
            setLoading(false);
        }
    }

    if (loading) {
        return <div>Loading...</div>;
    }
{/*}
    if (error) {
        return <div>{error}</div>;
    }
*/}

    return (
        <div className="dashboard">
            <div>
                <FunctionButton title="< Terug" isBackButton={true} />
            </div>
            <Heading pagename={dish.gerechtNaam} />

            {/* Dish Image */}
            <img 
                style={{ borderRadius: '12px', backgroundColor: 'white', padding: '20px' }} 
                height="300" 
                src={dish.fotoBestandsnaam} 
                alt={`${dish.gerechtNaam}`} 
            />
            <div key="buttons-row" className="buttons-row">
                <FunctionButton key="button-row-prepare" title={"Maak x keer"} onClick={() => setShowFormPrepare(true)} />
             </div>
            <div>
                {(error) 
                ? <p style={{color: 'red'}}>{error}</p> 
                : <p className="hidden"></p>}
            </div>
            {showFormPrepare && (
                <form method="POST" onSubmit={formikPrepare.handleSubmit}>
                  <div className='popup-content'>
                    <label>Hoeveel maaltijden?</label>
                    <input type="text" name="quantity" value={formikPrepare.values.quantity} onChange={formikPrepare.handleChange} />
                    <div>{(formikPrepare.touched.quantity && formikPrepare.errors.quantity) 
                                    ? <p style={{color: 'red'}}>{formikPrepare.errors.quantity}</p> 
                                    : <p className="hidden"></p>}
                    </div>
                        <div className="popup-buttons">
                        <button onClick={() => {
                            setError(null);
                            formikPrepare.resetForm();
                            setShowFormPrepare(false);}}>Annuleer</button>
                        <button type="submit">Ok</button>
                    </div>
                   </div>
                </form>
            )}  
        
            <Heading pagename="" subheading="Ingredienten van het gerecht" />
            {/* Render filtered food items in stock */}
            <div className="food-containers">
                {dish.gerechtIngredienten.length > 0 ? (
                  dish.gerechtIngredienten.map(gig => (
                    <div key={`div_${gig.id}`}>
                        <FoodContainer
                                key={gig.id}
                                foodId={gig.id}
                                foodName={gig.voedselItem.voedselItemNaam}
                                image={gig.voedselItem.fotoBestandsnaam}
                                quantity={gig.hoeveelheid}
                                measure={gig.eenheid}
                                category={gig.voedselItem.voedselgroep.voedselgroepNaam}
                                enough= {gig.hoeveelheid <= gig.voedselItem.voedselVoorraad[0]?.hoeveelheid}
                                foodcontainerClass="food-container"
                                onFoodContainerClick={null}
                            >
                            <ButtonDelete
                                key={`delete_${gig.id}`}
                                onClick={(e) => setShowDeletePopup(e, true, setIngredientToDelete(gig))}>
                                    <RiDeleteBinLine />                           
                        </ButtonDelete>
                        </FoodContainer>

                    </div>     
                    ))
                ) : (
                    <p>Er zijn geen ingrediënten ingevoerd voor dit gerecht.</p>
                )}
            </div>
             <div className="buttons-row">
               { !showForm && <button className="add-button" onClick={() => setShowForm(true)}>Voeg ingredient toe</button> }
            </div>           

            {showForm && (
                <form method="POST" className="popup" onSubmit={formik.handleSubmit}>
                  <div className='popup-content'>
                    <label>Hoeveelheid:</label>
                    <input type="text" name="quantity" value={formik.values.quantity} onChange={formik.handleChange} />
                    <div>{(formik.touched.quantity && formik.errors.quantity) 
                                    ? <p style={{color: 'red'}}>{formik.errors.quantity}</p> 
                                    : <p className="hidden"></p>}
                    </div>
                    <label>Categorie:
                        <select name="item" value={formik.values.item} onChange={formik.handleChange}>
                                <option key="groupOption_0" value="0">Maak je keuze</option>
                                {foodItems.map((s)  => (
                                    <option key={s.id} value= {s.id}>
                                        {s.voedselItemNaam} - {s.eenheid}
                                    </option>

                                ))}
                        </select>
                    </label>

                    <div>{(formik.touched.item && formik.errors.item) 
                        ? <p style={{color: 'red'}}>{formik.errors.category}</p> 
                        : <p className="hidden"></p>}
                    </div>
                    <div className="popup-buttons">
                        <button onClick={() => {
                            setError(null);
                            formik.resetForm();
                            setShowForm(false);}}>Annuleer</button>
                        <button type="submit">Voeg toe</button>
                    </div>
                   </div>
                </form>
            )}
            <div>
                <FunctionButton title="< Terug" isBackButton={true} />
            </div>

            {showDeletePopup && (
                <div className="popup">
                    <div className="popup-content">
                        <h2>Weet je zeker dat je {ingredientToDelete.voedselItem.voedselItemNaam} ( eenheid: {ingredientToDelete.eenheid}) wil wissen?</h2>
                        <div className="popup-buttons">
                            <button onClick={(e) => handleDelete(e,ingredientToDelete.id)}>Wis</button>
                            <button onClick={() => setShowDeletePopup(false)}>Nee</button>
                        </div>
                    </div>
                </div>
            )}
        </div>
    );
}
