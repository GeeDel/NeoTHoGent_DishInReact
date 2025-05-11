import React from "react";

const Heading = ({ pagename, subheading }) => {
  return (
    <div className="dashboard-heading">
      <h1>{pagename}</h1> 
      <h3 style={{width: '150%'}} className="dashboard-subheading">{subheading}</h3> {/* Use the passed subheading */}
    </div>
  );
};

export default Heading;
