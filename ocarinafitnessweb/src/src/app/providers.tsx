import { ChakraProvider, extendTheme } from '@chakra-ui/react'
import React from 'react'

const colors = {
    primary: "#79031D",
    secondary: "#EDB518",
    dark: "#000407",
    light: "#F5F7F7",
    sucess: "#14ac51",
    warning: "#c7920d",
    danger: "#de2121"

}

export const theme = extendTheme({ colors });

export default function Providers({children}: { children: React.ReactNode}) {
  return (
    <>
    <ChakraProvider theme={theme} resetCSS={true}>
        {children}
    </ChakraProvider>
    </>
  )
}
