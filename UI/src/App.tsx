import {  useEffect, useState } from 'react'
import './App.css'
import { List, ListItem, ListItemText, Typography } from '@mui/material';
import axios from 'axios';

//A React component is a Javascript function that returns JSX (Javascript + XML)

function App() {
//In order to remember something inside a component, I need to hook into react functionality. I can do that by using react hooks. The hook I am using is called use state

const [cards, setCards] = useState<Card[]>([]);

//The below function will execute its code once when the component above mounts
useEffect(() => 
{
  axios.get<Card[]>('https://localhost:5001/api/payments').
  then(response => setCards(response.data))
},[])

  return (
    <div>
      <Typography variant='h3'>PaymentSystem</Typography>
      <List>
        {cards.map((card) =>(
          <ListItem key={card.id}>
            <ListItemText>{card.cardNumber}</ListItemText>
          </ListItem>
        ))}
      </List>
    </div>
  )
}

export default App
