import React from 'react'

const ButtonDelete = (props) => {
    const { onClick, children } = props;
    return (
    <button
      onClick={onClick}
      position= "absolute"
      top="5px"
      right="5px"

    >
    {children}
    </button>        )
}

export default ButtonDelete