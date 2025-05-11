import { Axios } from 'axios';
import React, { createContext, useEffect,useState } from 'react'

export const AuthContext = createContext();

const AuthContextProvider = (props) => {
    const [user, setUser] = useState(null);
    const [isLoading, setIsLoading]= useState(null);

    useEffect(()=>{
        setIsLoading(true);
        (async ()=>{
            try{
                const response = await Axios.get("http://3000/users/verify",{
                    withCredentials: true,
                });
                setUser(response.data);
            }catch(error){
                console.log(error);
            }finally{
                setIsLoading(false);
            }
    })();
        },[])

  const login = async (email, password) => {
    setIsLoading(true);
    try {
      const response = await Axios.post(
        "http://localhost:4200/users/login",
        {
          email,
          password,
        },
        {
          withCredentials: true,
        }
      );
      setUser(response.data);
      return "success";
    } catch (err) {
      console.log(err);
      throw new Error(err);
    } finally {
      setIsLoading(false);
    }
  };      
  return (
    <AuthContext.Provider value={{login, user, isLoading}}>
        {props.children}
    </AuthContext.Provider>
  )
}

export default AuthContextProvider