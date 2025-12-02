import { reactive } from 'vue'
import { useRouter } from 'vue-router'
import axios from 'axios'

const API_URL = "http://localhost:8080/auth"

export function useLogin() {
  const router = useRouter()
  const form = reactive({
    email: '',
    password: ''
  })

  async function login() {
    if (!form.email || !form.password) {
      alert("Vul e-mail en wachtwoord in")
      return
    }

    try {
      const res = await axios.post(`${API_URL}/login`, {
        email: form.email,
        password: form.password
      })

      localStorage.setItem('user', JSON.stringify({
        id: res.data.id,
        email: res.data.email,
        token: res.data.token
      }))

      router.push('/dashboard')
    } catch (err: any) {
      console.error(err)
      alert(err.response?.data?.error ?? "Inloggen mislukt")
    }
  }

  return { form, login }
}
