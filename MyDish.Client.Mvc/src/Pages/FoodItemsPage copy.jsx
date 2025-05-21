import React, { useEffect, useState } from "react";
import FoodContainer from "../components/FoodContainer.jsx";
import Heading from "../components/Heading.jsx";
import FunctionButton from "../components/FunctionButton.jsx";
import axiosInstance from "../Api/api";

export default function FoodItemsPage() {
    const [foodItems, setFoodItems] = useState([]);
    const [showPopup, setShowPopup] = useState(false);
    const [newItem, setNewItem] = useState({
        foodName: "",
        expiryDate: "",
        stockDate: new Date().toISOString().split("T")[0],
        image: "",
        quantity: "",
        category: ""
    });

    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(null);

    useEffect(() => {
        const fetchFoodItems = async () => {
            try {
                const response = await axiosInstance.get("/VoedselItems"); //await axiosInstance.get("/FoodInStock");
                setFoodItems(response.data);
                console.log(response.data);
            } catch (error) {
                setError(error.response ? error.response.data : "Failed to fetch food items.");
            } finally {
                setLoading(false);
            }
        };

        fetchFoodItems();
    }, []);

    const sortByName = () => {
        const sortedItems = [...foodItems].sort((a, b) => a.name.localeCompare(b.name));
        setFoodItems(sortedItems);
    };

    const sortByExpiryDate = () => {
        const sortedItems = [...foodItems].sort((a, b) => new Date(a.expirationDate) - new Date(b.expirationDate));
        setFoodItems(sortedItems);
    };

    const sortByCategory = () => {
        const sortedItems = [...foodItems].sort((a, b) => a.foodGroupName.localeCompare(b.foodGroupName));
        setFoodItems(sortedItems);
    };

    const sortByStockDate = () => {
        const sortedItems = [...foodItems].sort((a, b) => new Date(a.stockDate) - new Date(b.stockDate));
        setFoodItems(sortedItems);
    };

    const addFoodItem = async () => {
        try {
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
    
            // Second request: Add food in stock
            const foodItemPayload = {
                productId: productId,
                name: newItem.foodName,
                itemType: "product",
                photoLink: newItem.image,
                stockDate: newItem.stockDate,
                expirationDate: newItem.expiryDate,
                quantity: Number(newItem.quantity),
            };
  {/*
    public string VoedselItemNaam { get; set; }
    public string VoedselItemPath { get; set; }
    public string Eenheid { get; set; } = null!;
    public byte IsVerwijderd { get; set; }
    public string FotoBestandsnaam { get; set; }
    public IEnumerable<IFormFile>? filesToUpload { get; set; }

    public int VoedselgroepId { get; set; }
  */}  
            const foodResponse = await axiosInstance.post("/VoedselItems", foodItemPayload);
            setFoodItems([...foodItems, foodResponse.data]);
    
            // Reset form and close popup
            setShowPopup(false);
            setNewItem({
                foodName: "",
                expiryDate: "",
                stockDate: new Date().toISOString().split("T")[0],
                image: "",
                quantity: "",
                category: ""
            });
        } catch (error) {
            setError("Failed to add food item. Please try again.");
        }
    };
    

    const handleInputChange = (e) => {
        const { name, value } = e.target;
        setNewItem({ ...newItem, [name]: value });
    };

    if (loading) return <div>Loading...</div>;
    if (error) return <div>Error: {error}</div>;

    return (
        <div className="dashboard">
            <div>
                <FunctionButton title=" < Back" isBackButton={true} />
            </div>
            <Heading subheading="Food items in stock" />
            <div className="buttons-row">
                <FunctionButton title={"Sort by name"} onClick={sortByName} />
                <FunctionButton title={"Sort by expiry date"} onClick={sortByExpiryDate} />
                <FunctionButton title={"Sort by category"} onClick={sortByCategory} />
                <FunctionButton title={"Sort by added date"} onClick={sortByStockDate} />
                <button className="add-button" onClick={() => setShowPopup(true)}>Add Food Item</button>
            </div>

            <div className="food-containers">
                {foodItems.length > 0 ? (
                    foodItems.map((item) => (
                        <FoodContainer
                            key={item.id}
                            foodName={item.voedselItemNaam}   //{item.name}
                          //  expiryDate={item.expirationDate}
                            image={item.fotoBestandsnaam}  //    {item.photoLink}
                            eenheid={item.eenheid}
                           // quantity={item.quantity}
                            voedselgroepId={item.voedselgroepId}
                           // category={item.foodGroupName}
                            foodId={item.id}
                          //  stockDate={item.stockDate}
                        />
                    ))
                ) : (
                    <p>No food items available.</p>
                )}
            </div>

            {showPopup && (
                <div className="popup">
                    <div className="popup-content">
                        <h2>Add New Food Item</h2>
                        <label>
                            Food Name:
                            <input type="text" name="foodName" value={newItem.foodName} onChange={handleInputChange} />
                        </label>
                        <label>
                            Expiry Date:
                            <input type="date" name="expiryDate" value={newItem.expiryDate} onChange={handleInputChange} />
                        </label>
                        <label>
                            Stock Date:
                            <input type="date" name="stockDate" value={newItem.stockDate} onChange={handleInputChange} />
                        </label>
                        <label>
                            Image URL:
                            <input type="text" name="image" value={newItem.image} onChange={handleInputChange} />
                        </label>
                        <label>
                            Quantity in grams:
                            <input type="number" name="quantity" value={newItem.quantity} onChange={handleInputChange} />
                        </label>
                        <label>
                            Category:
                            <select name="category" value={newItem.category} onChange={handleInputChange}>
                                <option value="">Select a category</option>
                                <option value="1">Citrus Fruits</option>
                                <option value="2">Berries</option>
                                <option value="3">Stone Fruits</option>
                                <option value="4">Pome Fruits</option>
                                <option value="5">Tropical Fruits</option>
                                <option value="6">Melons</option>
                                <option value="7">Exotic Fruits</option>
                                <option value="8">Fleshy Fruits</option>
                                <option value="9">Rice</option>
                                <option value="10">Oats</option>
                                <option value="11">Wheat</option>
                                <option value="12">Beef</option>
                                <option value="13">Lamb</option>
                                <option value="14">Pork</option>
                                <option value="15">Poultry</option>
                                <option value="16">Turkey</option>
                                <option value="17">Duck</option>
                                <option value="18">Processed Meats</option>
                                <option value="19">Leafy Greens</option>
                                <option value="20">Cabbage Vegetables</option>
                                <option value="21">Root Vegetables</option>
                                <option value="22">Allium Vegetables</option>
                                <option value="23">Nightshade Vegetables</option>
                                <option value="24">Squash and Gourds</option>
                                <option value="25">Mushrooms</option>
                                <option value="26">Milk</option>
                                <option value="27">Cheese</option>
                                <option value="28">Yogurt</option>
                                <option value="29">Butter</option>
                                <option value="30">Cream</option>
                                <option value="31">Beans</option>
                                <option value="32">Lentils</option>
                                <option value="33">Peas</option>
                                <option value="34">Animal Fats</option>
                                <option value="35">Plant-based Fats</option>
                                <option value="36">Oil's</option>
                                <option value="37">Fish</option>
                                <option value="38">Shellfish</option>
                                <option value="39">Cakes</option>
                                <option value="40">Pastries</option>
                                <option value="41">Candies</option>
                                <option value="42">Ice Cream</option>
                                <option value="43">Cookies</option>
                                <option value="44">Aromatic Spices</option>
                                <option value="45">Heat-Spicy Spices</option>
                                <option value="46">Earthy Spices</option>
                                <option value="47">Sweet Spices</option>
                                <option value="48">Water-based Beverages</option>
                                <option value="49">Coffee-based Beverages</option>
                                <option value="50">Tea-based Beverages</option>
                                <option value="51">Juices</option>
                                <option value="52">Soft Drinks</option>
                                <option value="54">Biers</option>
                                <option value="55">Wines</option>
                                <option value="56">Whiskey</option>
                                <option value="57">Rum</option>
                                <option value="58">Spirits</option>
                                <option value="59">Cold sauces</option>
                                <option value="60">Warm sauces</option>
                                <option value="61">Long Pastas</option>
                                <option value="63">Short Pasta</option>
                                <option value="64">Baked breads</option>
                                <option value="65">Steamed breads</option>
                                <option value="66">Pan breads</option>
                                <option value="67">Sweet breads</option>
                            </select>
                        </label>
                        <div className="popup-buttons">
                            <button onClick={addFoodItem}>Add Item</button>
                            <button onClick={() => setShowPopup(false)}>Cancel</button>
                        </div>
                    </div>
                </div>
            )}
        </div>
    );
}
