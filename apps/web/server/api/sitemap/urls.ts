export default defineEventHandler(
    async () => {

        const posts = await $fetch('https://localhost:5256/api/public/posts')

        return posts.map((post: any) => ({
            loc: `/blog/${post.slug}`
        }))
    }
)