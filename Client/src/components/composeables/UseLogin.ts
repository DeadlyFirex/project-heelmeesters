import { reactive, ref } from 'vue'
import { useRouter } from 'vue-router'
import axios from 'axios'

const API_URL = "http://localhost:8080/auth"

export function useLogin() {
  const router = useRouter()
  const form = reactive({
    email: '',
    password: ''
  })
  const errorMessage = ref<string | null>(null)

  async function login() {
    if (!form.email || !form.password) {
      //if something goes wrong with login, errormessage will be sent to vue component
      errorMessage.value = "Vul e-mail en wachtwoord in"
      return
    }

    try {
      const res = await axios.post(`${API_URL}/login`, {
        email: form.email,
        password: form.password
      })

      // add id and email and token to localhost
      localStorage.setItem('user', JSON.stringify({
        id: res.data.id,
        email: res.data.email,
        token: res.data.token
      }))

      router.push('/dashboard')
    } catch (err: any) {
      console.error(err)
      errorMessage.value =
        err.response?.data?.error ?? 'Er ging iets mis bij het inloggen'    }
  }

  return { form, login, errorMessage }
}
