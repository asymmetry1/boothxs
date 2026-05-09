import axios from 'axios';
import express from 'express';
import https from 'https';
import cors from 'cors';

const app = express();
app.use(cors());

const agent = new https.Agent({
  rejectUnauthorized: false
});

app.get('/api-call', async (req, res) => {
  try {
    const response = await axios.get('https://localhost:7096/camera', {
      httpsAgent: agent
    });

    res.json(response.data);
  } catch (error) {
    console.error('Relay error:', error.message);
    res.status(500).json({ error: 'Failed to reach .NET API' });
  }
});

app.listen(3000, () => console.log('Node relay listening on port 3000'))
