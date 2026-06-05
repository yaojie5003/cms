export default defineEventHandler(async () => {
    const posts = await $fetch('https://localhost:5256/api/public/posts')
    const items = posts.map((post: any) => `<item><title>${post.title}</title><link>
            https://your-domain.com/blog/${post.slug}
          </link>
        </item>
      `
    ).join('')

    return `
    <rss version="2.0">
      <channel>
        <title>
          Your Blog
        </title>
        ${items}
      </channel>
    </rss>
    `
}
)