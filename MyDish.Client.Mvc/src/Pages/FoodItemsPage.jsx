import React, { useEffect, useState } from "react";
import FoodContainer from "../components/FoodContainer.jsx";
import Heading from "../components/Heading.jsx";
import FunctionButton from "../components/FunctionButton.jsx";
import axiosInstance from "../Api/api";
import { useFormik } from "formik";
import * as Yup from "yup";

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
        filesToUpload: Yup.mixed().optional()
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
    const [showPopup, setShowPopup] = useState(false);
    const [newItem, setNewItem] = useState({
        foodName: "",
        image: "",
        category: "",
        unity: "",
        filesToUpload: []
    });
  
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);

    useEffect(() => {
        const fetchFoodItems = async () => {
            try {
                const response = await axiosInstance.get("/VoedselItems"); //await axiosInstance.get("/FoodInStock");
                setFoodItems(response.data);
                // Get vedselgroepen
                const groepResponse = await axiosInstance.get("/voedselgroep");
                setFoodGroups(groepResponse.data);

            } catch (error) {
                setError(error.response ? error.response.data : "Failed to fetch food items.");
            } finally {
                setLoading(false);
            }
        };

        fetchFoodItems();
    }, []);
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

{/*}
    const sortByStockDate = () => {
        const sortedItems = [...foodItems].sort((a, b) => new Date(a.stockDate) - new Date(b.stockDate));
        setFoodItems(sortedItems);
    };
*/}
    const addFoodItem = async () => {
        try {
    {/*
            // First request: Add product
            const productPayload = {
                unitId: 1,
                name: newItem.foodName,
                foodGroupTypeId: Number(newItem.category),
                photoLink: ""
            };
    
            const productResponse = await axiosInstance.post("/Products", productPayload);
            const productId = productResponse.data.id; // Assuming 'id' is returned from the response
    
            if (!productId) {
                throw new Error("Failed to retrieve product ID");
            }
    */}


            // Second request: Add food in stock
            const foodItemPayload = {
                VoedselItemNaam: newItem.foodName,
                VoedselItemPath: "",
                Eenheid: newItem.unity,
                VoedselgroepId: parseInt(newItem.category),
                FotoBestandsnaam: newItem.filesToUpload[0].name,
                filesToUpload: newItem.filesToUpload,
                isVerwijderd: false
            };

            const foodResponse = await axiosInstance.postForm("/voedselitems", foodItemPayload,
                { withCredentials: true },
                {Headers: {"Content-Type": "multipart/form-data"} });
            setFoodItems([...foodItems, foodResponse.data]);
    
            // Reset form and close popup
            setShowPopup(false);
            setNewItem({
                foodName: "",
                image: "",
                category: "",
                unity: "",
                filesToUpload:[]

            });
        } catch (error) {
            setError(`Failed to add food item. Please try again.
                Error: ${error}`);
        }
    };
    

    const handleInputChange = (e) => {
        const { name, value } = e.target;
        setNewItem({ ...newItem, [name]: value });
    };

    if (loading) return <div>Loading...</div>;
    if (error) return <div>Error: {error}</div>;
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
{/*
                <FunctionButton title={"Sorteer op vervaldatum"} onClick={sortByExpiryDate} />
                <FunctionButton title={"Sorteer op datum in"} onClick={sortByStockDate} />
*/}
                <button className="add-button" onClick={() => setShowPopup(true)}>Voeg een item toe</button>
            </div>

            <div className="food-containers">
                {foodItems.length > 0 ? (
                    foodItems.map((item) => (
                        <FoodContainer
                            key={item.id}
                            foodName={item.voedselItemNaam} 
                            image={item.fotoBestandsnaam}  
                            measure={item.eenheid}
                            voedselgroepId={item.voedselgroepId}
                            category={item.voedselgroep.voedselgroepNaam}
                            foodId={item.id}
                        />
                    ))
                ) : (
                    <p>Geen voedselitems gevonden.</p>
                )}
            </div>

            {showPopup && (
                <form className="popup"  encType="multipart/form-data">
                    <div className="popup-content">
                        <h2>Voeg een item toe</h2>
                        <label>
                            Item naam:
                            <input type="text" name="foodName" value={newItem.foodName} onChange={handleInputChange} />
                        </label>

                        <label
                            htmlFor="filesToUpload" className="text-blue-400">
                                Jouw foto: kies (maximum) één bestand (jpeg, jpg, png) 
                        </label>

                       <input className="text-blue-400"
                            type="file" name="filesToUpload" id="filesToUpload" accept=".jpg,.jpeg,.png"
                            multiple
                            onChange={(e) => {
                                setNewItem({ ...newItem, 'filesToUpload': e.currentTarget.files});}
                            } /> 
                        <label>
                            Eenheid:
                            <input type="text" name="unity" value={newItem.unity} onChange={handleInputChange} />
                        </label>
                        <label>
                            Categorie:
                            <select name="category" value={newItem.category} onChange={handleInputChange}>
                                    {foodGroups.map((s)  => (
                                        <option key={s.id} value= {s.id}>
                                            {s.voedselgroepNaam}
                                        </option>

                                    ))}
                            </select>
                        </label>
                        <div className="popup-buttons">
                            <button onClick={() => setShowPopup(false)}>Annuleer</button>
                            <button onClick={addFoodItem}>Voeg toe</button>
                        </div>
                    </div>
                </form>
            )}
        </div>
    );
}
