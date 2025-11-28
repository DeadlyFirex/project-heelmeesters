<template>
    <div class="users-component">
        <h1>Users</h1>
        <p>This component demonstrates fetching users from the server.</p>

        <div v-if="loading" class="loading">
            Loading... Please refresh once the ASP.NET backend has started.
        </div>

        <div v-if="users" class="content">
            <table>
                <thead>
                    <tr>
                        <th>Id</th>
                        <th>Email</th>
                        <th>Role</th>
                        <th>Birth Date</th>
                        <th>Gender</th>
                        <th>BigNumber</th>
                        <th>Specialisme</th>
                        <th>Email Verified</th>
                    </tr>
                </thead>
                <tbody>
                    <tr v-for="user in users" :key="user.id">
                        <td>{{ user.id }}</td>
                        <td>{{ user.email }}</td>
                        <td>{{ user.role }}</td>
                        <td>{{ user.birthDate }}</td>
                        <td>{{ user.gender ?? '-' }}</td>
                        <td>{{ user.bigNumber ?? '-' }}</td>
                        <td>{{ user.specialisme ?? '-' }}</td>
                        <td>{{ user.emailVerified }}</td>
                    </tr>
                </tbody>
            </table>
        </div>
    </div>
</template>

<script lang="ts">
import { defineComponent } from 'vue';

interface User {
    id: number;
    email: string;
    role: string;
    birthDate: string;
    gender?: string | null;
    bigNumber?: string | null;
    specialisme?: string | null;
    emailVerified: boolean;
}

interface Data {
    loading: boolean;
    users: User[] | null;
}

export default defineComponent({
    data(): Data {
        return {
            loading: false,
            users: null
        };
    },
    async created() {
        await this.fetchData();
    },
    watch: {
        '$route': 'fetchData'
    },
    methods: {
        async fetchData() {
            this.users = null;
            this.loading = true;

            const response = await fetch('users'); // <-- endpoint aanpassen
            if (response.ok) {
                this.users = await response.json();
            } else {
                console.error('Failed to fetch users:', response.statusText);
            }

            this.loading = false;
        }
    }
});
</script>

<style scoped>
th {
    font-weight: bold;
}

th, td {
    padding-left: 0.5rem;
    padding-right: 0.5rem;
}

.users-component {
    text-align: center;
}

table {
    margin-left: auto;
    margin-right: auto;
    border-collapse: collapse;
}

table, th, td {
    border: 1px solid #ccc;
}
</style>
