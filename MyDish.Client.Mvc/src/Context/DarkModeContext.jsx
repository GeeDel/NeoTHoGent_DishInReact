import React, { createContext, useState } from "react";

export const DarkModeContext = createContext();

const DarkModeContextProvider = (props) => {
  const [isDarkMode, setIsDarkMode] = useState(false);

  const toggleDarkMode = () => {
    setIsDarkMode((prevState) => !prevState);
  };

  return (
    <DarkModeContext.Provider
      value={{ isDarkMode: isDarkMode, toggleDarkMode: toggleDarkMode }}>
      {props.children}
    </DarkModeContext.Provider>
  );
};

export default DarkModeContextProvider;
